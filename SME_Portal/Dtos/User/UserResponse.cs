using SME_Portal.Dtos;

namespace SME_Portal.Dtos.User
{
    public class UserResponse : ServiceResponse
    {
        public string UserId {  get; set; }
        public string UserName { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Gender { get; set; }
        public DateTime DOB { get; set; }
    }
}
