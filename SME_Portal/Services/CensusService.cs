using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SME_Portal.Data;
using SME_Portal.Dtos.Census;
using SME_Portal.Dtos.Clients;
using SME_Portal.Helpers;
using SME_Portal.Interfaces;
using SME_Portal.Models;

namespace SME_Portal.Services
{
    public class CensusService : BaseRepository<Census>, ICensus
    {
        private readonly ApplicationDbContext _context;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMemoryCache _cache;
        public CensusService(ApplicationDbContext context, IUnitOfWork unitOfWork, IMemoryCache cache) : base(context)
        {
            _context = context;
            _unitOfWork = unitOfWork;
            _cache = cache;
        }
        public async Task<byte[]> DownloadCensusList(string PolicyCode)
        {
            return MemberSheetValidator.DownloadCensusList(PolicyCode, _context); 
        }

        public async Task<List<DataOfCensus>> GetCensusList(string PolicyCode)
        {
            var output = new List<DataOfCensus>();
            var policy = _context.Policies.FirstOrDefault(o => o.Code == PolicyCode);
            var census = _context.Census.Include(o=>o.Endorsement).Where(o => o.PolicyId == policy.Id).ToList(); 
            foreach (var item in census)
            {
                if (item.Endorsement?.Status == Models.Enums.EndrosmentStatus.Pending)
                    continue;
                output.Add(new DataOfCensus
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
                });
            }
            return output;
        }

    }
}
