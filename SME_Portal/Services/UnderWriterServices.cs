using Azure;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Localization;
using SME_Portal.Data;
using SME_Portal.Dtos.Messages;
using SME_Portal.Interfaces;

namespace SME_Portal.Services
{
    public class UnderWriterServices :  IUnderWriterServices
    {
        private readonly ApplicationDbContext _context;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMemoryCache _cache;

        public UnderWriterServices(ApplicationDbContext context, IUnitOfWork unitOfWork, IMemoryCache cache) 
        {
            _context = context;
            _unitOfWork = unitOfWork;
            _cache = cache;
        }

       
    }
}
