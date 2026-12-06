using System.ComponentModel.DataAnnotations;

namespace SME_Portal.Dtos.User
{
    public class LoginDto
    {
        
       // public string Username { get; set; }
        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }
    }
}
