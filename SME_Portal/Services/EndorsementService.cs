using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Localization;
using SME_Portal.Data;
using SME_Portal.Dtos.Census;
using SME_Portal.Dtos.Endorsement;
using SME_Portal.Dtos.Policy;
using SME_Portal.Helpers;
using SME_Portal.Interfaces;
using SME_Portal.Models;
using SME_Portal.Models.Enums;
using System.Linq;

namespace SME_Portal.Services
{
    public class EndorsementService : BaseRepository<Models.Endorsement>, IEndorsement
    {
        private readonly ApplicationDbContext _context;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<string> _localizer;
        private readonly IMemoryCache _cache;
        private readonly IHttpContextAccessor _httpContext;

        public EndorsementService(ApplicationDbContext context, IUnitOfWork unitOfWork, IMemoryCache cache, IHttpContextAccessor httpContext) : base(context)
        {
            _context = context;
            _unitOfWork = unitOfWork;
            _cache = cache;
            _httpContext = httpContext;
        }

        public async Task<AddEndorsementResponse> AddEndorsement(AddEndorsementDto addEndorsement)
        {
            var response = new AddEndorsementResponse(); 
            using var transation = await _context.Database.BeginTransactionAsync();
            try
            {
                int count = 0;
                var policy = (await _unitOfWork.PolicyServices.GetPoliciesCached()).FirstOrDefault(o => o.Code == addEndorsement.PolicyCode);
                if(policy == null)
                {
                    response.Message = "Not Found Policy";
                    return response;
                }
                var QuotedCategories = _context.QuotedCategories.AsNoTracking().Where(o => o.PolicyId == policy.Id).Select(o => o.Category).ToHashSet();
                if (QuotedCategories! != null && QuotedCategories.Count() == 0)
                {
                    response.Message = "Policy Must Contain Categories";
                    return response;
                }
                var storedEmirateId = _context.Census.Select(o => o.EmiratesID).ToHashSet();
                var result = MemberSheetValidator.Validate(addEndorsement.file, QuotedCategories, storedEmirateId,InceptionDate: policy.InceptionDate);

                if (result != null && result.Count() > 0)
                {
                    foreach (var item in result)
                        response.Message += item + "\n";
                    return response;
                }
               
                var userId = await _unitOfWork.UserResolverService.GetUserId();
                if(userId == string.Empty)
                {
                    response.Message = "Must Login";
                    return response;
                }
                var endros = new Endorsement()
                {
                    CreatedAt = DateTime.Now,
                    CreatedBy = userId,
                    EndorsementType = Models.Enums.EndorsementType.Add,
                    PolicyId = policy.Id,
                    Status = Models.Enums.EndrosmentStatus.Pending
                };
                _context.Add(endros);
                count = _context.SaveChanges();
                if(count == 0)
                {
                    response.Message = "Error in Saving Endorsment";
                    return response;

                }
                MemberSheetValidator.listOfMembers.ForEach(o => o.PolicyId = policy.Id);
                MemberSheetValidator.listOfMembers.ForEach(o => o.EndorsementId = endros.Id);
                MemberSheetValidator.listOfMembers.ForEach(o => o.Status = Models.Enums.EndrosmentStatus.Pending);
                _context.Census.AddRange(MemberSheetValidator.listOfMembers);
                count = _context.SaveChanges();
                if (count == 0)
                {
                    response.Message = "Error in Saving listOfMembers";
                    await transation.RollbackAsync();
                    return response;
                }
                await transation.CommitAsync();
            }
            catch (Exception ex)
            {
                response.Message = ex.InnerException!=null? ex.InnerException.Message: ex.Message;
            }

            return response;
        }
        public async Task<RemoveEndorsementResponse> RemoveEndorsement(RemoveEndorsementDto removeEndorsement)
        {
            var response = new RemoveEndorsementResponse();
            using var transation = await _context.Database.BeginTransactionAsync();
            try
            {
                int count = 0;
                var policy = (await _unitOfWork.PolicyServices.GetPoliciesCached()).FirstOrDefault(o => o.Code == removeEndorsement.PolicyCode);
                if (policy == null)
                {
                    response.Message = "Not Found Policy";
                    return response;
                }
                var userId = await _unitOfWork.UserResolverService.GetUserId();
                if (userId == string.Empty)
                {
                    response.Message = "Must Login";
                    return response;
                }
                var result = MemberSheetValidator.GetRemovedUsers(removeEndorsement.file);

                var endros = new Endorsement()
                {
                    CreatedAt = DateTime.Now,
                    CreatedBy = userId,
                    EndorsementType = Models.Enums.EndorsementType.Remove,
                    PolicyId = policy.Id,
                    Status = Models.Enums.EndrosmentStatus.Pending
                };
                _context.Add(endros);
                count = _context.SaveChanges();
                if (count == 0)
                {
                    response.Message = "Error in Saving Endorsment";
                    return response;

                }

                var removedIds = result
                .Select(e => e.Id)
                .Distinct()
                .ToList();

                var listOfCensus = _context.Census
                    .Where(o => removedIds.Contains(o.Id))
                    .ToList();


                listOfCensus.ForEach(o => o.EndorsementId = endros.Id);
                listOfCensus.ForEach(o => o.Status = Models.Enums.EndrosmentStatus.Pending);
                //listOfCensus.ForEach(o => o.IsDeleted = true);

                count = _context.SaveChanges();
                if (count == 0)
                {
                    response.Message = "Error in Saving listOfMembers";
                    await transation.RollbackAsync();
                    return response;
                }
                await transation.CommitAsync();
            }
            catch (Exception ex)
            {
                response.Message = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
            }

            return response;
        }


        //public async Task<List<EndorsementRequestsDto>> GetEndorsementRequests(string PolicyCode)
        public async Task<List<EndorsementRequestsDto>> GetEndorsementRequests()
        {
            return await _context.Endorsements
                .AsNoTracking()
                .Select(e => new EndorsementRequestsDto
                {
                    EndrosmentId = e.Id,                    // endorsement id, not policy id
                    EndorsementType = e.EndorsementType,
                    Status = e.Status,
                    CreatedAt = e.CreatedAt.Value,             // or e.Policy.CreatedAt if that's truly intended
                    CreatedBy = e.CreatedBy,
                    ClientName = e.policy.client.clientName,
                    PolicyCode = e.policy.Code,
                })
                .ToListAsync();
        }
        public async Task<EndorsementDetailsDto> GetEndorsementDetails(int EndorsementId)
        {
            var response =new EndorsementDetailsDto();
            var endro = _context.Endorsements.AsNoTracking().Include(o=>o.AssignedUser).Include(o=>o.policy).ThenInclude(o=>o.client).FirstOrDefault(o => o.Id == EndorsementId);
            if(endro == null)
            {
                response.Message = "Invalid Endrosment ID";  
                return response;
            }
            var Broker = _context.Users.FirstOrDefault(o => o.Id == endro.CreatedBy);
            var dataOfCensus = new List<DataOfCensus>();
            var List = _context.Census.IgnoreQueryFilters().Where(o => o.EndorsementId == endro.Id/*&&o.Status == EndrosmentStatus.Pending*/).ToList();

            response.CreatedAt = endro.CreatedAt.Value;
            response.CreatedBy = endro.CreatedBy;
            response.EndorsementType = endro.EndorsementType;
            response.EndrosmentId = endro.Id;
            response.Status = endro.Status;
            response.BrokerName = Broker.UserName;
            response.ClientName = endro.policy.client.clientName;
            response.dataOfCensus = List.Adapt<List<DataOfCensus>>();
            response.AssignedUser = endro.AssignedUser?.UserName;
            response.PolicyId = endro.PolicyId;
            var PolicyDetails = await _unitOfWork.PolicyServices.GetPolicyDetails(endro.PolicyId);
            response.Code = PolicyDetails.Code;
            response.Submitted = PolicyDetails.Submitted;
            response.ClientType = PolicyDetails.ClientType;
            response.TradeLicenceNumber = PolicyDetails.TradeLicenceNumber;
            response.TradeLicenceExpiry = PolicyDetails.TradeLicenceExpiry;
            response.VATregistered = PolicyDetails.VATregistered;
            response.VATNumberOrTRN = PolicyDetails.VATNumberOrTRN;
            response.Emirate = PolicyDetails.Emirate;
            response.QuoteOfferReference = PolicyDetails.QuoteOfferReference;
            response.InceptionDate = PolicyDetails.InceptionDate;
            response.QuotedCategories = PolicyDetails.QuotedCategories;
            response.COC = PolicyDetails.COC;
            response.MessageDetails = PolicyDetails.MessageDetails;
            response.AssiginedToId = endro.AssignedToUserId;

            /*var Messages = await _context.MessagesOfPolices
              .AsNoTracking()
              .Where(o => o.PolicyId == endro.PolicyId)
              .ToListAsync();

            foreach (var msg in Messages)
            {
                response.MessageDetails.Add(new Dtos.Messages.MessageDetails
                {
                    Message = msg.Message,
                    UserName = _context.Users.FirstOrDefault(o => o.Id == msg.userId).UserName,
                    isErrorCorrectionMessage = msg.isErrorCorrectionMessage,
                    CreatedAt = msg.CreatedAt,
                    FileName = msg.FileName,
                    MessageId = msg.Id

                });
            }*/
           
            return response;
        }


        public async Task<ChangeStatusOfEndrosmentResponse> ChangeStatusOfEndorsement(int EndorsementId, EndrosmentStatus status)
        {
            var response = new ChangeStatusOfEndrosmentResponse();

            var endro = await _context.Endorsements.FirstOrDefaultAsync(o => o.Id == EndorsementId);

            if (endro == null)
            {
                response.Message = "Endorsement Not found";
                return response;
            }

            if (endro.Status == status)
            {
                response.Message = "No Changes";
                return response;
            }

            endro.Status = status;
            
            if (status == EndrosmentStatus.Approved || status == EndrosmentStatus.Rejected)
            {
                var Census = _context.Census.IgnoreQueryFilters().Where(o => o.EndorsementId == EndorsementId).ToList();
                Census.ForEach(o => o.Status = status);
                if (endro.EndorsementType == EndorsementType.Remove && status == EndrosmentStatus.Approved)
                    Census.ForEach(o => o.IsDeleted = true); 
            }
            await _context.SaveChangesAsync();

            return response;
        }

        public async Task<AssignUnderWriterToEndrosmentResponse> AssignUnderWriterToEndrosment(string userId, int EndorsementId)
        {
            var response = new AssignUnderWriterToEndrosmentResponse();

            var endrosment = await _context.Endorsements.FirstOrDefaultAsync(o => o.Id == EndorsementId);
            if (endrosment == null)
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

            if (endrosment.AssignedToUserId == userId)
            {
                // Already assigned: nothing to change, not an error
                return response;
            }

            endrosment.AssignedToUserId = userId;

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

        public async Task<ResubmitEndroResponse> Resubmit(ResubmitEndroDto resubmit)
        {
            var response = new ResubmitEndroResponse();
            using var transation = await _context.Database.BeginTransactionAsync();
            try
            {
                var Endro = await _context.Endorsements.FirstOrDefaultAsync(o => o.Id == resubmit.EndrosmentId);
                if (Endro == null) { response.Message = "Endorsement not found."; return response; }

                var policy = await _context.Policies.FirstOrDefaultAsync(o => o.Id == Endro.PolicyId);
                if (policy == null) { response.Message = "Policy not found."; return response; }




                var Categories = _context.QuotedCategories.Where(o => o.PolicyId == policy.Id).Select(o=>o.Category).ToList();

                var oldMembers = await _context.Census.IgnoreQueryFilters().Where(o => o.EndorsementId == Endro.Id).ToListAsync();
                _context.Census.RemoveRange(oldMembers);
                _context.SaveChanges();


                var storedEmirateId = _context.Census.IgnoreQueryFilters().Select(o => o.EmiratesID).ToHashSet();
                var errors = MemberSheetValidator.Validate(resubmit.CensusFile, Categories.ToHashSet(), storedEmirateId,InceptionDate:policy.InceptionDate);
                if (errors != null && errors.Any())
                {
                    response.Message = string.Join("\n", errors);
                    return response;
                }
                // Copy immediately (ideally the validator should return this instead of a static list)
                var members = MemberSheetValidator.listOfMembers.ToList();

             

                
                Endro.EndorsementType = resubmit.EndorsementType;

                // ---- 3. Replace census members ----

                members.ForEach(m => m.PolicyId = policy.Id);
                members.ForEach(m => m.EndorsementId = Endro.Id);
                members.ForEach(m => m.Status = EndrosmentStatus.Pending);
                _context.Census.AddRange(members);



                Endro.Status = EndrosmentStatus.Resubmitted;

                await _context.SaveChangesAsync();
                await transation.CommitAsync();
            }
            catch (Exception ex)
            {
                response.Message = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                await transation.RollbackAsync();
            }
            return response;
        }





    }
}
