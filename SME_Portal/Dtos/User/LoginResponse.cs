using SME_Portal.Dtos;

namespace SME_Portal.Dtos.User
{
    public class LoginResponse: ServiceResponse
    {
        public string token { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public string Id { get; set; }
        public string Name {  get; set; }
        public int? CedentId {  get; set; }
        public bool EmailConfirmed { get; set; }
        public string Password { get; set; }
    }


}
