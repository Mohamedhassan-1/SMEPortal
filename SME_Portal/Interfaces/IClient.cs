using SME_Portal.Dtos.Clients;
using SME_Portal.Dtos.Permissions;

namespace SME_Portal.Interfaces
{
    public interface IClient
    {
        Task<List<GetAllClientsResponse>> GetAllClients();
    }
}
