using SME_Portal.Models.Enums;

namespace SME_Portal.Dtos.User
{
    public class VerifyUserDto
    {
        public string Email { get; set; }
        public string Code { get; set; }
        public CodePurpose purpose { get; set; }
       
        }
}
