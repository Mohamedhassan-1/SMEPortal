using SME_Portal.Dtos.User;
using SME_Portal.Models;
using SME_Portal.Models.Enums;

namespace SME_Portal.Interfaces
{
    public interface IEmailVerificationService
    {
        Task SendCodeAsync(ApplicationUser user, CodePurpose purpose);
        Task<(bool ok, string? error)> VerifyAsync(VerifyUserDto verifyUser);
    }
}
