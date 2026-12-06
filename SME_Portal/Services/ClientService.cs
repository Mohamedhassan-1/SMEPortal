using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using SME_Portal.Data;
using SME_Portal.Dtos.Clients;
using SME_Portal.Interfaces;
using SME_Portal.Models;

namespace SME_Portal.Services
{
    public class ClientService : BaseRepository<ApplicationUser>, IClient
    {
        private readonly ApplicationDbContext _context;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMemoryCache _cache;
        public ClientService(ApplicationDbContext context, IUnitOfWork unitOfWork,IMemoryCache cache) : base(context)
        {
            _context = context;
            _unitOfWork = unitOfWork;
            _cache = cache;
        }

        public async Task<List<GetAllClientsResponse>> GetAllClients()
        {
            var allClients = _context.Clients.ToList();
            var response = new List<GetAllClientsResponse>();
            foreach (var client in allClients)
            {
                response.Add(new GetAllClientsResponse
                {
                    clientName = client.clientName,
                    clientType = client.clientType,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = client.CreatedBy,
                    Emirate = client.Emirate,
                    Id = client.Id,
                    TradeLicenceExpire = client.TradeLicenceExpire,
                    TradeLicenceNumber = client.TradeLicenceNumber,
                    HasVatRegister = client.HasVatRegister,
                    VATNumberOrTRN = client.VATNumberOrTRN
                   
                });
            }
            return response;

        }
    }
}
