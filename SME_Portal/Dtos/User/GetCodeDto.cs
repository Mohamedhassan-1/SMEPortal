using SME_Portal.Models.Enums;

namespace SME_Portal.Dtos.User
{
    public class GetCodeDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public CodePurpose Purpose { get; set; }
    }
}
