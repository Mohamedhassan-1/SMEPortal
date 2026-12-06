using SME_Portal.Dtos;
using SME_Portal.Dtos.User;
using System.Runtime.InteropServices;

namespace SME_Portal.Interfaces
{
    public interface IAuthService
    {
        Task<ServiceResponse> Register(RegisterDto requestData, [Optional] System.Data.Common.DbTransaction transaction, [Optional] bool IsSeed);
        Task<LoginResponse> Login(LoginDto requestData);
        Task<GetAllUsersResponse> GetAllUsers();
        Task<UserResponse> GetCustomerByIdAsync(string id);
        Task<ServiceResponse> UpdateUserInfoAsync(UserUpdateDTO userUpdate);
        Task<ServiceResponse> Logout(string token, DateTime expiry);
        Task<List<GetAllUnderWriter>> GetAllUnderWriter();
        Task<ServiceResponse> SendCode(GetCodeDto request);
        Task ForgotPassword(ForgotPasswordDto dto);
        Task<ServiceResponse> ResetPassword(ResetPasswordDto dto);
        //  Task<bool> IsTokenBlacklistedAsync(string token);
    }
}
