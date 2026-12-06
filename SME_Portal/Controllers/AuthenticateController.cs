using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SME_Portal.Dtos.User;
using SME_Portal.Filters;
using SME_Portal.Interfaces;
using SME_Portal.Models.Enums;
using System.IdentityModel.Tokens.Jwt;

namespace SME_Portal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticateController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuthenticateController(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
        }

        [HttpPost("Register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
            if(model.Role == Models.Enums.Roles.Admin)
            {
                return BadRequest("Must Select Role Broker Or UnderWriter");
            }
            //model.Role = Models.Enums.Roles.UnderWriter;
            var result = await _unitOfWork.AuthService.Register(model, IsSeed: false);
            if (result.Message == string.Empty)
                return Ok();
            return BadRequest(result.Message);
        }


        [HttpPost("SendCode")]
        [AllowAnonymous]
        public async Task<IActionResult> SendCode([FromBody] GetCodeDto request)
        {
           // request.Purpose = CodePurpose.EmailVerification;
            var result = await _unitOfWork.AuthService.SendCode(request);
            if (result.Message == string.Empty)
                return Ok();
            return BadRequest(result.Message);
        }

        [HttpPost("Login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            var result = await _unitOfWork.AuthService.Login(model);
            if (result.Message == string.Empty)
                return Ok(result);
            return BadRequest(result);
        }

        [HttpPost("VerifyUser")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyUser([FromBody] VerifyUserDto verifyUser)
        {
            var result = await _unitOfWork.EmailVerificationService.VerifyAsync(verifyUser);
            if (result.ok)
                return Ok();
            return BadRequest(result.error);
        }


        [HttpPost("forgot-password")]
        [EnableRateLimiting("resend")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
        {
            await _unitOfWork.AuthService.ForgotPassword(dto);
            // Same response either way, so attackers can't discover which emails exist
            return Ok("If the account exists, a reset code was sent.");
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
        {
            var response = await _unitOfWork.AuthService.ResetPassword(dto);
            if(response.Message == string.Empty) return Ok();
            return BadRequest(response.Message);
        }

        [HttpGet("ViewAllUsers")]
        [Authorize(Permissions.User.View)]
        public async Task<IActionResult> ViewAllUsers()
        {
            var result = await _unitOfWork.AuthService.GetAllUsers();
            if (result.Message == string.Empty)
                return Ok(result.users);
            return BadRequest(result.Message);
        }

        [HttpGet("GetCustomerById")]
        [Authorize(Permissions.User.View)]
        public async Task<IActionResult> GetCustomerById(string id)
        {
            var result = await _unitOfWork.AuthService.GetCustomerByIdAsync(id);
            if (result.Message == string.Empty)
                return Ok(result);
            return BadRequest(result.Message);
        }
        [HttpPost("UpdateUserInfo")]
        public async Task<IActionResult> UpdateUserInfo(UserUpdateDTO userUpdate)
        {
            var result = await _unitOfWork.AuthService.UpdateUserInfoAsync(userUpdate);
            if (result.Message == string.Empty)
                return Ok(result);
            return BadRequest(result.Message);
        }

        [HttpPost("Logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");

            if (string.IsNullOrEmpty(token))
                return BadRequest("Token not found");

            var jwtHandler = new JwtSecurityTokenHandler();
            var jwtToken = jwtHandler.ReadJwtToken(token);
            var expiry = jwtToken.ValidTo;

            var result = await _unitOfWork.AuthService.Logout(token, expiry);
            if (result.Message == string.Empty)
                return Ok(result);
            return BadRequest(result.Message);
        }

        [HttpGet("GetAllUnderWriter")]
        public async Task<IActionResult> GetAllUnderWriter()
        {
            var result = await _unitOfWork.AuthService.GetAllUnderWriter();
            return Ok(result);
        }

    }
}
