using System.ComponentModel.DataAnnotations;
using SME_Portal.Models.Enums;

namespace SME_Portal.Dtos.User
{
    public class UserUpdateDTO
    {
        [Required]
        public string UserName { get; set; }
        [Required]
        public string UserId {  get; set; }
        [Required]
        public string Email {  get; set; }
        [Required]
        public string CurrentPassword {  get; set; }
        [Required]
        public string NewPassword { get; set; }
        [Required]
        public string ConfirmNewPassword { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        [Phone(ErrorMessage = "Invalid mobile number format")]
        public string PhoneNumber { get; set; }
        [Required]
        public string Gender { get; set; }
        [Required]
        public Roles Role { get; set; }
        [Required]
        public DateTime DateOfBirth { get; set; }
    }
}
