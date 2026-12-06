using Azure;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Localization;
using Newtonsoft.Json;
using SME_Portal.Data;
using SME_Portal.Dtos.Policy;
using SME_Portal.Helpers;
using SME_Portal.Interfaces;
using SME_Portal.Models;
using SME_Portal.Models.Enums;
using System.ComponentModel;
using System.Security.Claims;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static SME_Portal.Filters.Permissions;

namespace SME_Portal.Services
{
    public class PolicyServices : BaseRepository<Models.Policy>, IPolicyServices
    {
        private readonly ApplicationDbContext _context;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<string> _localizer;
        private readonly IMemoryCache _cache;
        private readonly IHttpContextAccessor _httpContext;
        private readonly string PoliciesCacheKey;
        private static readonly SemaphoreSlim _lock = new(1, 1);
        public PolicyServices(ApplicationDbContext context, IUnitOfWork unitOfWork,  IMemoryCache cache, IHttpContextAccessor httpContext) : base(context)
        {
            _context = context;
            _unitOfWork = unitOfWork;
            _cache = cache;
            _httpContext = httpContext;
            PoliciesCacheKey = "policies:all";
        }

        public async Task<List<Policy>> GetPoliciesCached()
        {
            // 1. Fast path: already cached
            if (_cache.TryGetValue(PoliciesCacheKey, out List<Policy>? cached) && cached != null)
                return cached;

            // 2. Only one request loads from the DB; the others wait
            await _lock.WaitAsync();
            try
            {
                // Check again: another request may have filled the cache while we waited
                if (_cache.TryGetValue(PoliciesCacheKey, out cached) && cached != null)
                    return cached;

                var policies = await _context.Policies.ToListAsync();

                var options = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(30))  // hard limit
                    .SetSlidingExpiration(TimeSpan.FromMinutes(2))    // refresh if used often
                    .SetPriority(CacheItemPriority.Normal);

                _cache.Set(PoliciesCacheKey, policies, options);
                return policies;
            }
            finally
            {
                _lock.Release();
            }
        }
        // Call this whenever a policy is created, updated or deleted
        public void InvalidatePoliciesCache() => _cache.Remove(PoliciesCacheKey);

        public async Task<int?> GetLatestPolicyCode(DateTime inception)

        {
            var policy = await _context.Policies.AsNoTracking().Where(x => !string.IsNullOrEmpty(x.JsonCode)&& x.InceptionDate.Year == inception.Year).
                OrderByDescending(p => p.Id).FirstOrDefaultAsync();
            if (policy == null)
                return 0;
            else
            {

                var p = JsonConvert.DeserializeObject<PolicyCode>(policy.JsonCode)?.Serial;
                return p;
            }
        }
        public string CreateCode()
        {
            return JsonConvert.SerializeObject(this);
        }
        public async Task<string> CreatePolicyCode(DateTime InceptionDate)
        {
            var code = new PolicyCode
            {
                Policy = "PC",
                Year = InceptionDate.Year,
                prefx = "0000"
            };
            var latestPolicy = await GetLatestPolicyCode(InceptionDate);
            if (latestPolicy == null || latestPolicy.Value == 0)
                code.Serial = 1;
            else
                code.Serial = latestPolicy.Value + 1;

            return code.CreateCode();
        }
        public List<string> GetAllCategories(string QuotedCategories)
        {
            if (string.IsNullOrWhiteSpace(QuotedCategories))
                return new List<string>();

            return QuotedCategories
                .Split(',')
                .Select(c => c.Trim())
                .Where(c => c != "")
                .ToList();
        }
        
        public async Task<UpdatePolicyConfirmationResponse> UpdatePolicyConfirmation(UpdatePolicyConfirmationDto updatePolicy)
        {
            var response = new UpdatePolicyConfirmationResponse();

            var policy = await _context.Policies
                .FirstOrDefaultAsync(o => o.Id == updatePolicy.policyId);
            if (policy == null)
            {
                response.Message = "Policy not found.";
                return response;
            }

            var client = await _context.Clients
                .FirstOrDefaultAsync(o => o.Id == policy.ClientId);
            if (client == null)
            {
                response.Message = "Client not found.";
                return response;
            }

            // Compute first, so nothing is changed if this throws
            var newCategories = GetAllCategories(updatePolicy.quotedCategories);

            // Replace categories
            var oldCategories = await _context.QuotedCategories
                .Where(o => o.PolicyId == policy.Id)
                .ToListAsync();
            _context.QuotedCategories.RemoveRange(oldCategories);

            _context.QuotedCategories.AddRange(newCategories.Select(item => new QuotedCategories
            {
                Category = item,
                PolicyId = policy.Id
            }));

            // Client
            client.clientName = updatePolicy.clientName;
            client.clientType = updatePolicy.clientType;
            client.Emirate = updatePolicy.emirate;
            client.HasVatRegister = updatePolicy.hasVatRegister;
            client.TradeLicenceExpire = updatePolicy.tradeLicenceExpire;
            client.TradeLicenceNumber = updatePolicy.tradeLicenceNumber;
            client.VATNumberOrTRN = updatePolicy.vatNumberOrTRN;

            // Policy
            policy.HasCOC = updatePolicy.hasCOC;
            policy.InceptionDate = updatePolicy.inceptionDate;
            policy.offerReference = updatePolicy.offerReference;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                response.Message = "Update Not Saved Yet.";
            }
            InvalidatePoliciesCache();
            await GetPoliciesCached();

            return response;
        }
        public async Task<AddPolicyConfirmationResponse> AddNewPolicyConfirmation(AddNewPolicyConfirmationDto addNewPolicy)
        {
            var response =new AddPolicyConfirmationResponse();  
            using var transation  = await _context.Database.BeginTransactionAsync();  
            try
            {
                if(addNewPolicy.TradeLicenceExpire< DateTime.Today)
                {
                    response.Message = "Trade Licence Expire inValid";
                    return response;
                }
                var newClient = new Client();
                int count = 0;
                var userId = await _unitOfWork.UserResolverService.GetUserId();
                if (userId == string.Empty)
                {
                    response.Message = "Must Login";
                    return response;
                }
               var BrokerName = _context.Users.FirstOrDefault(o => o.Id == userId).UserName;

                if (addNewPolicy.isNewClient)
                {
                    newClient = new Client 
                    {
                        clientName = addNewPolicy.clientName,
                        clientType = addNewPolicy.clientType,
                        Emirate = addNewPolicy.Emirate,
                        TradeLicenceExpire = addNewPolicy.TradeLicenceExpire,
                        TradeLicenceNumber = addNewPolicy.TradeLicenceNumber,
                        HasVatRegister = addNewPolicy.HasVatRegister,
                        VATNumberOrTRN = addNewPolicy.VATNumberOrTRN,
                        CreatedAt = DateTime.Now,
                        CreatedBy = userId
                    };
                    _context.Clients.Add(newClient);
                    count  = _context.SaveChanges();
                    if(count==0)
                    {
                        response.Message = $"Error In Saving New Clinet {addNewPolicy.clientName}";
                        return response;
                    }
                }
                else
                {
                    newClient =  _context.Clients.FirstOrDefault(o => o.Id == addNewPolicy.ClientId);
                   // newClient.Id = addNewPolicy.ClientId.Value;
                    newClient.clientName = addNewPolicy.clientName;
                    newClient.clientType = addNewPolicy.clientType;
                    newClient.Emirate = addNewPolicy.Emirate;
                    newClient.TradeLicenceExpire = addNewPolicy.TradeLicenceExpire;
                    newClient.TradeLicenceNumber = addNewPolicy.TradeLicenceNumber;
                    newClient.HasVatRegister = addNewPolicy.HasVatRegister;
                    newClient.VATNumberOrTRN = addNewPolicy.VATNumberOrTRN;
                    newClient.CreatedAt = DateTime.Now;
                    newClient.CreatedBy = userId;
                    count = _context.SaveChanges();
                }


                    var policy = new Policy();

                var latestPolicy = await CreatePolicyCode(addNewPolicy.InceptionDate);
                policy.JsonCode = latestPolicy;
                policy.Code = string.IsNullOrEmpty(policy.JsonCode) ? string.Empty : JsonConvert.DeserializeObject<PolicyCode>(policy.JsonCode)?.ReturnPolicyCode();
                if(addNewPolicy.HasVatRegister && addNewPolicy.VATNumberOrTRN == null)
                {
                    response.Message = $"Must Add VAT Number Or TRN";
                    await transation.RollbackAsync();
                    return response;
                }
                policy.HasCOC = addNewPolicy.HasCOC;
                policy.offerReference = addNewPolicy.offerReference;

                if (addNewPolicy.isNewClient)
                {
                    policy.ClientId = newClient.Id;
                }
                else
                {
                    policy.ClientId = addNewPolicy.ClientId.Value;
                }
                policy.Status = Models.Enums.PolicyStatus.Draft;
                policy.CreatedAt = DateTime.Now;
                policy.CreatedBy = userId;
                policy.BrokerName = BrokerName;
                policy.InceptionDate = addNewPolicy.InceptionDate;
                _context.Policies.Add(policy);
                count = _context.SaveChanges();
                if (count == 0)
                {
                    response.Message = $"Error In Saving New Policy";
                    await transation.RollbackAsync();
                    return response;
                }

                var ListOfCategories = GetAllCategories(addNewPolicy.QuotedCategories);
                foreach(var item in ListOfCategories)
                {
                    _context.QuotedCategories.Add(new QuotedCategories
                    {
                        Category = item,
                        PolicyId = policy.Id
                    });
                }

                count = _context.SaveChanges();
                if (count == 0)
                {
                    response.Message = $"Error In Saving Questions";
                    await transation.RollbackAsync();
                    return response;
                }
                response.policyId = policy.Id;
                await transation.CommitAsync();
            }
            catch (Exception ex)
            {
                response.Message = ex.InnerException!=null?ex.InnerException.Message:ex.Message;
            }
            InvalidatePoliciesCache();
            await GetPoliciesCached();
            return response;
        }

        public async Task<AddFilesInPolicyResponse> AddFilesInPolicy(AddFilesInPolicy Files)
        {
            var response = new AddFilesInPolicyResponse();
            using var transation = await _context.Database.BeginTransactionAsync();
            try
            {
                int count = 0;
                var policy = _context.Policies.FirstOrDefault(o => o.Id == Files.policyId);
                if (policy == null)
                {
                    response.Message = "InvalidPolicyId";
                    return response;
                }
                var QuotedCategories = _context.QuotedCategories.AsNoTracking().Where(o => o.PolicyId == policy.Id).Select(o=>o.Category).ToHashSet();
                if(QuotedCategories!!=null && QuotedCategories.Count()==0)
                {
                    response.Message = "Policy Must Contain Categories";
                    return response;
                }

                var storedEmirateId = _context.Census.Select(o => o.EmiratesID).ToHashSet();

                var result =  MemberSheetValidator.Validate(Files.CensusFile, QuotedCategories, storedEmirateId,InceptionDate: policy.InceptionDate);
                if(result!=null && result.Count() > 0)
                {
                    foreach (var item in result)
                        response.Message += item + "\n";
                    return response;
                }
                else
                {
                    // Check PrincipalEmiratesID Exisit in In Field Of Emirate Id Before Or Not 
                   /* var exisitEmIds = MemberSheetValidator.listOfMembers.Select(o => o.EmiratesID).ToHashSet();
                    foreach (var item in MemberSheetValidator.listOfMembers)
                        if (!storedEmirateId.Contains(item.PrincipalEmiratesID) || !exisitEmIds.Contains(item.PrincipalEmiratesID))
                            response.Message += "Principal Emirates ID In Row {} Not Found ";

                    if (response.Message != string.Empty)
                        return response;*/

                    MemberSheetValidator.listOfMembers.ForEach(o => o.PolicyId = policy.Id);
                    MemberSheetValidator.listOfMembers.ForEach(o => o.Status = EndrosmentStatus.Approved);
                    _context.Census.AddRange(MemberSheetValidator.listOfMembers);
                    count = _context.SaveChanges();
                }



                if (Files.ConfirmedQuote != null)
                {
                    using var Bytes = new MemoryStream();
                    await Files.ConfirmedQuote.CopyToAsync(Bytes);
                    _context.PolicyFiles.Add(new PolicyFiles
                    {
                        ContentType = Files.ConfirmedQuote.ContentType,
                        Data = Bytes.ToArray(),
                        FileName = Files.ConfirmedQuote.FileName,
                        Size = Files.ConfirmedQuote.Length,
                        PolicyId = policy.Id,
                        type = Models.Enums.TypeOfFile.ConfirmedQuote
                    });
                    count = _context.SaveChanges();
                    if (count == 0)
                    {
                        response.Message = "Error in Saving Confirmed Quote";
                        await transation.RollbackAsync();
                        return response;

                    }
                }
                if (Files.TradelicenceCopy != null)
                {
                    using var Bytes = new MemoryStream();
                    await Files.TradelicenceCopy.CopyToAsync(Bytes);
                    _context.PolicyFiles.Add(new PolicyFiles
                    {
                        ContentType = Files.TradelicenceCopy.ContentType,
                        Data = Bytes.ToArray(),
                        FileName = Files.TradelicenceCopy.FileName,
                        Size = Files.TradelicenceCopy.Length,
                        PolicyId = policy.Id,
                        type = Models.Enums.TypeOfFile.TradeLicenceCopy
                    });
                    count = _context.SaveChanges();
                    if (count == 0)
                    {
                        response.Message = "Error in Saving Trade licence";
                        await transation.RollbackAsync();
                        return response;

                    }
                }
                //if (policy.HasVatRegister && Files.VATCertificate != null)
                {
                    using var Bytes = new MemoryStream();
                    await Files.VATCertificate.CopyToAsync(Bytes);
                    _context.PolicyFiles.Add(new PolicyFiles
                    {
                        ContentType = Files.VATCertificate.ContentType,
                        Data = Bytes.ToArray(),
                        FileName = Files.VATCertificate.FileName,
                        Size = Files.VATCertificate.Length,
                        PolicyId = policy.Id,
                        type = Models.Enums.TypeOfFile.VATCertificate
                    });
                    count = _context.SaveChanges();
                    if (count == 0)
                    {
                        response.Message = "Error in Saving VATCertificate";
                        await transation.RollbackAsync();
                        return response;

                    }
                }

                if (policy.HasCOC && Files.COC != null)
                {
                    using var Bytes = new MemoryStream();
                    await Files.COC.CopyToAsync(Bytes);
                    _context.PolicyFiles.Add(new PolicyFiles
                    {
                        ContentType = Files.COC.ContentType,
                        Data = Bytes.ToArray(),
                        FileName = Files.COC.FileName,
                        Size = Files.COC.Length,
                        PolicyId = policy.Id,
                        type = Models.Enums.TypeOfFile.COC
                    });
                    count = _context.SaveChanges();
                    if (count == 0)
                    {
                        response.Message = "Error in Saving COC File";
                        await transation.RollbackAsync();
                        return response;

                    }
                }

                if (Files.CensusFile != null)
                {
                    using var Bytes = new MemoryStream();
                    await Files.CensusFile.CopyToAsync(Bytes);
                    _context.PolicyFiles.Add(new PolicyFiles
                    {
                        ContentType = Files.CensusFile.ContentType,
                        Data = Bytes.ToArray(),
                        FileName = Files.CensusFile.FileName,
                        Size = Files.CensusFile.Length,
                        PolicyId = policy.Id,
                        type = Models.Enums.TypeOfFile.CensusList
                    });
                    count = _context.SaveChanges();
                    if (count == 0)
                    {
                        response.Message = "Error in Saving COC File";
                        await transation.RollbackAsync();
                        return response;

                    }
                }
                policy.Status = Models.Enums.PolicyStatus.Submitted;
               
                policy.Submitted = DateTime.Now;
                _context.SaveChanges();
                await transation.CommitAsync();

            }
            catch (Exception ex)
            {
                response.Message = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
            }
            InvalidatePoliciesCache();
            await GetPoliciesCached();
            return response;
        }
        public async Task<List<GetAllPoliciesResponse>> GetAllPolicies()
        {
            var response = new List<GetAllPoliciesResponse>();
            var Policies = await GetPoliciesCached();

            foreach (var policy in Policies)
            {
                response.Add(new GetAllPoliciesResponse
                {
                    BrokerName = policy.BrokerName,
                    ClientName = _context.Clients.FirstOrDefault(o => o.Id == policy.ClientId).clientName,
                    Code = policy.Code,
                    CreatedAt = (DateTime)policy.CreatedAt,
                    Status = policy.Status,
                    Submitted = policy.Submitted,
                    Id = policy.Id


                });
            }
            return response;
        }

        public async Task<ChangeStatusOfPolicyResponse> ChangeStatusOfPolicy(int policyId, PolicyStatus status)
        {
            var response = new ChangeStatusOfPolicyResponse();

            var policy =  (await GetPoliciesCached()).FirstOrDefault(o => o.Id == policyId);

            if (policy == null)
            {
                response.Message = "Policy not found";
                return response;
            }

            if (policy.Status == status)
            {
                response.Message = "No Changes";
                return response;
            }

            policy.Status = status;
            await _context.SaveChangesAsync();


            InvalidatePoliciesCache();
            await GetPoliciesCached();

            return response;
        }
       
        
        public async Task<PolicyDetails> GetPolicyDetails(int policyId)
        {
            var policy = (await GetPoliciesCached())
                .FirstOrDefault(o => o.Id == policyId)
                ?? throw new KeyNotFoundException($"Policy {policyId} not found");

            var client = await _context.Clients
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.Id == policy.ClientId)
                ?? throw new KeyNotFoundException($"Client {policy.ClientId} not found");

            var categories = await _context.QuotedCategories 
                .AsNoTracking()
                .Where(o => o.PolicyId == policyId)
                .Select(o => o.Category)
                .ToListAsync();

            var Messages = await _context.MessagesOfPolices
               .AsNoTracking()
               .Where(o => o.PolicyId == policyId)
               .ToListAsync();

            var census = await _context.Census
                .AsNoTracking()
                .Where(o => o.PolicyId == policyId)
                .Select(item => new Dtos.Census.DataOfCensus
                {
                    Id = item.Id,
                    Category = item.Category,
                    CreatedAt = item.CreatedAt,
                    CreatedBy = item.CreatedBy,
                    DOB = item.DOB,
                    EffectiveDate = item.EffectiveDate,
                    EmirateOfVisa = item.EmirateOfVisa,
                    EmiratesID = item.EmiratesID,
                    FullName = item.FullName,
                    Geneder = item.Geneder,
                    MaritalStatus = item.MaritalStatus,
                    Nationality = item.Nationality,
                    PassportNO = item.PassportNO,
                    PrincipalEmiratesID = item.PrincipalEmiratesID,
                    Relation = item.Relation,
                    VisaFileNo = item.VisaFileNo,
                })
                .ToListAsync();

            // One query for all files; keep the latest file per type
            var files = (await _context.PolicyFiles 
                    .AsNoTracking()
                    .Where(f => f.PolicyId == policyId)
                    .ToListAsync())
                .OrderByDescending(f => f.CreatedAt)
                .GroupBy(f => f.type)
                .ToDictionary(g => g.Key, g => g.First());

            files.TryGetValue(Models.Enums.TypeOfFile.ConfirmedQuote, out var confirmedQuote);
            files.TryGetValue(Models.Enums.TypeOfFile.CensusList, out var censusList);
            files.TryGetValue(Models.Enums.TypeOfFile.TradeLicenceCopy, out var tradeLicence);
            files.TryGetValue(Models.Enums.TypeOfFile.VATCertificate, out var vatCertificate);
            files.TryGetValue(Models.Enums.TypeOfFile.COC, out var coc);

            string? assignedTo = null;
            string? assignedToId = null;

            if (policy.AssignedToUserId != null)
            {
                var user = await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(o => o.Id == policy.AssignedToUserId);

                assignedTo = user.FirstName + " " + user.LastName;
                assignedToId = user.Id;
            }

            var response = new PolicyDetails
            {
                Id = policy.Id,
                InceptionDate = policy.InceptionDate,
                Submitted = policy.Submitted,
                COC = policy.HasCOC == true ? "Yes" : "No",
                QuoteOfferReference = policy.offerReference,
                QuotedCategories = string.Join(", ", categories),
                Code = policy.Code,
                BrokerName = policy.BrokerName,
                Status = policy.Status,

                Emirate = client.Emirate,
                VATNumberOrTRN = client.VATNumberOrTRN,
                VATregistered = client.HasVatRegister == true ? "Yes" : "No",
                ClientType = client.clientType.ToString(),
                ClientName = client.clientName,
                TradeLicenceNumber = client.TradeLicenceNumber,
                TradeLicenceExpiry = client.TradeLicenceExpire,

                Confirmedquote = ToFormFile(confirmedQuote, $"Confirmed quote (signed / stamped acceptance) {policy.Code}"),
                Censuslist = ToFormFile(censusList, $"Census list (portal Excel template) {policy.Code}"),
                TradelicenceCopy = ToFormFile(tradeLicence, $"Trade licence copy {policy.Code}"),
                VATCertificate = ToFormFile(vatCertificate, $"VAT certificate {policy.Code}"),
                COCFile = ToFormFile(coc, $"Certificate of Continuity (COC) from previous insurer {policy.Code}"),
                
                ConfirmedquoteId = confirmedQuote?.Id,
                CensuslistId = censusList?.Id,
                TradelicenceCopyId = tradeLicence?.Id,
                VATCertificateId = vatCertificate?.Id,
                COCFileId = coc?.Id,
                AssiginedTo = assignedTo,
                AssiginedToId = assignedToId
            };

            response.dataOfCensus.AddRange(census);
            foreach (var msg in Messages)
            {
                response.MessageDetails.Add(new Dtos.Messages.MessageDetails
                {
                    Message = msg.Message,
                    UserName = _context.Users.FirstOrDefault(o=>o.Id== msg.userId).UserName,
                    isErrorCorrectionMessage = msg.isErrorCorrectionMessage,
                    CreatedAt = msg.CreatedAt,
                    FileName = msg.FileName,
                    MessageId = msg.Id

                });
            }

            return response;
        }

        private static IFormFile? ToFormFile(PolicyFiles? file, string fieldName)
        {
            if (file == null || file.Data == null) return null;

            return new FormFile(new MemoryStream(file.Data), 0, file.Data.Length, fieldName, file.FileName)
            {
                Headers = new HeaderDictionary(),
                ContentType = file.ContentType
            };
        }

        public async Task<AssignUnderWriterToPolicyResponse> AssignUnderWriterToPolicy(string userId, int policyId)
        {
            var response = new AssignUnderWriterToPolicyResponse();

            var policy = (await GetPoliciesCached()).FirstOrDefault(o => o.Id == policyId);
            if (policy == null)
            {
                response.Message = "Policy not found.";
                return response;
            }

            var userExists = await _context.Users.AnyAsync(o => o.Id == userId);
            if (!userExists)
            {
                response.Message = "Underwriter not found.";
                return response;
            }

            if (policy.AssignedToUserId == userId)
            {
                // Already assigned: nothing to change, not an error
                return response;
            }

            policy.AssignedToUserId = userId;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                response.Message = "Update Not Saved Yet.";
            }

            return response;
        }
       
        
        public async Task<ResubmitResponse> Resubmit(ResubmitDto resubmit)
        {
            var response = new ResubmitResponse();
            using var transation = await _context.Database.BeginTransactionAsync();
            try
            {

                var policy = (await GetPoliciesCached()).FirstOrDefault(o => o.Id == resubmit.policyId);
                if (policy == null) { response.Message = "Policy not found."; return response; }

                var client = await _context.Clients.FirstOrDefaultAsync(o => o.Id == policy.ClientId);
                if (client == null) { response.Message = "Client not found."; return response; }

                // ---- 1. Validate everything first ----
                if (resubmit.CensusFile == null)
                {
                    response.Message = "Census file is required.";
                    return response;
                }
                if (resubmit.hasVatRegister == true && resubmit.VATCertificate == null)
                {
                    response.Message = "VAT certificate is required for VAT-registered clients.";
                    return response;
                }
                if (resubmit.hasCOC == true && resubmit.COC == null)
                {
                    response.Message = "COC file is required.";
                    return response;
                }

                var newCategories = GetAllCategories(resubmit.quotedCategories);

                var oldMembers = await _context.Census.Where(o => o.PolicyId == policy.Id).ToListAsync();
                _context.Census.RemoveRange(oldMembers);
                _context.SaveChanges();


                var storedEmirateId = _context.Census.Select(o => o.EmiratesID).ToHashSet();
                var errors = MemberSheetValidator.Validate(resubmit.CensusFile, newCategories.ToHashSet(), storedEmirateId, InceptionDate: policy.InceptionDate );
                if (errors != null && errors.Any())
                {
                    response.Message = string.Join("\n", errors);
                    return response;
                }
                // Copy immediately (ideally the validator should return this instead of a static list)
                var members = MemberSheetValidator.listOfMembers.ToList();

                // ---- 2. Update data ----
                var oldCategories = await _context.QuotedCategories
                    .Where(o => o.PolicyId == policy.Id).ToListAsync();
                _context.QuotedCategories.RemoveRange(oldCategories);
                _context.QuotedCategories.AddRange(newCategories.Select(c => new QuotedCategories
                {
                    Category = c,
                    PolicyId = policy.Id
                }));

                client.clientName = resubmit.clientName;
                client.clientType = resubmit.clientType;
                client.Emirate = resubmit.emirate;
                client.HasVatRegister = resubmit.hasVatRegister;
                client.TradeLicenceExpire = resubmit.tradeLicenceExpire;
                client.TradeLicenceNumber = resubmit.tradeLicenceNumber;
                client.VATNumberOrTRN = resubmit.vatNumberOrTRN;

                policy.HasCOC = resubmit.hasCOC;
                policy.InceptionDate = resubmit.inceptionDate;
                policy.offerReference = resubmit.offerReference;

                // ---- 3. Replace census members ----

                members.ForEach(m => m.PolicyId = policy.Id);
                _context.Census.AddRange(members);

                // ---- 4. Replace only the files that were uploaded ----
                var uploads = new (IFormFile? File, TypeOfFile Type)[]
                {
            (resubmit.ConfirmedQuote,   TypeOfFile.ConfirmedQuote),
            (resubmit.TradelicenceCopy, TypeOfFile.TradeLicenceCopy),
            (resubmit.VATCertificate,   TypeOfFile.VATCertificate),
            (resubmit.COC,              TypeOfFile.COC),
            (resubmit.CensusFile,       TypeOfFile.CensusList),
                };

                var oldFiles = await _context.PolicyFiles.Where(o => o.PolicyId == policy.Id).ToListAsync();

                foreach (var (file, type) in uploads)
                {
                    if (file == null) continue;

                    _context.PolicyFiles.RemoveRange(oldFiles.Where(f => f.type == type));
                    _context.PolicyFiles.Add(await ToPolicyFile(file, policy.Id, type));
                }

                policy.Status = PolicyStatus.Submitted;

                await _context.SaveChangesAsync();
                await transation.CommitAsync   ();
            }
            catch(Exception ex)
            {
                response.Message = ex.InnerException!=null?ex.InnerException.Message:ex.Message;
                await transation.RollbackAsync ();
            }
            return response;
        }

        private static async Task<PolicyFiles> ToPolicyFile(IFormFile file, int policyId, TypeOfFile type)
        {
            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);

            return new PolicyFiles
            {
                PolicyId = policyId,
                FileName = file.FileName,
                ContentType = file.ContentType,
                Size = file.Length,
                Data = ms.ToArray(),
                type = type
            };
        }

        public async Task<PolicyFileDownloadDto> DownLoadFile(int fileId)
        {
            return await _context.PolicyFiles
           .AsNoTracking()
           .Where(o => o.Id == fileId)
           .Select(o => new PolicyFileDownloadDto
           {
               FileName = o.FileName,
               ContentType = o.ContentType,
               Data = o.Data
           })
           .FirstOrDefaultAsync();
        }
    }
}
