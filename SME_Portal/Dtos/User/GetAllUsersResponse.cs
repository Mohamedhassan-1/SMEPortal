using SME_Portal.Dtos;

namespace SME_Portal.Dtos.User
{
    public class GetAllUsersResponse : ServiceResponse
    {
        public List<UserResponse> users = new();
    }
}
