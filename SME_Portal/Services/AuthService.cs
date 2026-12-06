using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;
using SME_Portal.Data;
using SME_Portal.Dtos;
using SME_Portal.Dtos.User;
using SME_Portal.Filters;
using SME_Portal.Interfaces;
using SME_Portal.Models;
using SME_Portal.Models.Enums;
using System.IdentityModel.Tokens.Jwt;
using System.Runtime.InteropServices;
using System.Security.Claims;
using System.Text;
using static SME_Portal.Filters.Permissions;

namespace SME_Portal.Services
{
    public class AuthService : BaseRepository<ApplicationUser>, IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly IMemoryCache _cache;
        private readonly IEmailVerificationService _verification;
        public AuthService(ApplicationDbContext context, IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager, IConfiguration configuration, IMemoryCache cache, IEmailVerificationService verification) : base(context)
        {
            _context = context;
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _cache = cache;
            _verification = verification;
        }
        public async Task<ServiceResponse> SendCode(GetCodeDto request)
        {
            var result = await Login(new LoginDto
            {
                Email = request.Email,

                Password = request.Password,
            });
            if(result.Message != string.Empty)
                return new ServiceResponse { Message = result.Message };
            var user = _context.Users.FirstOrDefault(o => o.Email == request.Email);
            if (!user.EmailConfirmed)
                await _verification.SendCodeAsync(user, request.Purpose);
            return new();
        }
        public async Task<ServiceResponse> Register(RegisterDto requestData,
        System.Data.Common.DbTransaction? transaction = null, bool IsSeed = false)
        {
            var output = new ServiceResponse();
            ApplicationUser applicationUser = null;

            IDbContextTransaction? ownTrans = null;     // only set if WE create the transaction
            if (transaction == null)
            {
                ownTrans = await _context.Database.BeginTransactionAsync();
                transaction = ownTrans.GetDbTransaction();
            }
            else
            {
                await _context.Database.UseTransactionAsync(transaction);
            }

            try
            {
                if (//await _userManager.FindByNameAsync(requestData.UserName) is not null
                    //||
                    await _userManager.FindByEmailAsync(requestData.Email) is not null
                    )
                {
                    output.Message = "User already exists!";
                    return output;
                }

                if (await _context.Users.AnyAsync(o => o.PhoneNumber == requestData.PhoneNumber))
                {
                    output.Message = "Phone Number Is Already Exists!";
                    return output;
                }

                applicationUser = new()
                {
                    FirstName = requestData.FirstName,
                    LastName = requestData.LastName,
                    Gender = requestData.Gender,
                    CreatedAt = DateTime.UtcNow,
                    DateOfBirth = requestData.DateOfBirth,
                    isActive = true,
                    Role = requestData.Role,
                    UserName = requestData.Email,
                    Email = requestData.Email,
                    PhoneNumber = requestData.PhoneNumber,
                    EmailConfirmed = IsSeed
                };

                var resultOfCreateUser = await _userManager.CreateAsync(applicationUser, requestData.Password);
                if (!resultOfCreateUser.Succeeded)
                {
                    output.Message = string.Join(" | ", resultOfCreateUser.Errors.Select(e => e.Description));
                    await transaction.RollbackAsync();
                    return output;
                }

                var roleResult = await _userManager.AddToRoleAsync(applicationUser, requestData.Role.ToString());
                if (!roleResult.Succeeded)
                {
                    output.Message = string.Join(" | ", roleResult.Errors.Select(e => e.Description));
                    await transaction.RollbackAsync();
                    return output;
                }

                if (ownTrans != null)
                    await ownTrans.CommitAsync();          // commit through the EF object
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();         // was missing await
                output.Message = $"An unexpected error occurred while processing your request. Error: {ex.InnerException?.Message ?? ex.Message}";
            }
            finally
            {
                if (ownTrans != null)
                    await ownTrans.DisposeAsync();         // this is what clears CurrentTransaction
            }
            return output;
        }
        /*
        public async Task<ServiceResponse> Register(RegisterDto requestData, [Optional] System.Data.Common.DbTransaction transaction, [Optional] bool fromCedent)
        {
            var output = new ServiceResponse();
            bool MakeCommit = transaction == null ? true : false;  
            if (transaction == null)
            {
                var Trans = _context.Database.BeginTransaction();
                transaction = Trans.GetDbTransaction();
            }
            else
            {
                _context.Database.UseTransaction(transaction);
            }
            //  await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                if (await _userManager.FindByNameAsync(requestData.UserName) is not null
                       || await _userManager.FindByEmailAsync(requestData.Email) is not null)
                {
                    output.Message = "User already exists!";
                    return output;
                }

                if (await _context.Users.FirstOrDefaultAsync(o => o.PhoneNumber == requestData.PhoneNumber) is not null)
                {
                    output.Message = "Phone Number Is Already Exists!";
                    return output;
                }
                ApplicationUser applicationUser = new()
                {
                    FirstName = requestData.FirstName,
                    LastName = requestData.LastName,
                    Gender = requestData.Gender,
                    CreatedAt = DateTime.UtcNow,
                    DateOfBirth = requestData.DateOfBirth,
                    isActive = true,
                    Role = requestData.Role,
                    UserName = requestData.UserName,
                    Email = requestData.Email,
                    PhoneNumber = requestData.PhoneNumber
                };

                var resultOfCreateUser = await _userManager.CreateAsync(applicationUser, requestData.Password);

                if (!resultOfCreateUser.Succeeded)
                {
                    var errorMessages = resultOfCreateUser.Errors
                     .Select(e => e.Description)
                     .ToList();

                    output.Message = string.Join(" | ", errorMessages);
                    await transaction.RollbackAsync();
                    return output;
                }
                await _userManager.AddToRoleAsync(applicationUser, requestData.Role.ToString());
                if (MakeCommit)
                    await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                transaction.RollbackAsync();
                output.Message = $"An unexpected error occurred while processing your request. Error: {ex.InnerException?.Message ?? ex.Message}";
            }
            finally
            {
                if (MakeCommit)
                    await transaction.DisposeAsync();  // clears CurrentTransaction
            }
            return output;
        }*/

        private async Task<JwtSecurityToken> CreateJwtToken(ApplicationUser user)
        {
            // var userClaims = await _userManager.GetClaimsAsync(user);
            var roles = await _userManager.GetRolesAsync(user);
            var claims = new List<Claim>();

            foreach (var role in roles)
                claims.Add(new Claim("roles", role));

            claims.Add(new Claim(JwtRegisteredClaimNames.Sub, user.UserName));
            claims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
            claims.Add(new Claim(JwtRegisteredClaimNames.Email, user.Email));
            claims.Add(new Claim("userId", user.Id));

            if (roles.Contains("Admin"))
            {
                var permisionList = Permissions.GenerateAllPermissions();
                foreach (var permission in permisionList)
                {
                    claims.Add(new Claim("Permission", permission));
                }
            }
            else if (roles.Contains("Broker"))
            {
                var permisionList = Permissions.GeneratePermissionsList(Modules.Broker.ToString());
                foreach (var permission in permisionList)
                {
                    claims.Add(new Claim("Permission", permission));
                }
            }
            else if (roles.Contains("UnderWriter"))
            {
                var permisionList = Permissions.GeneratePermissionsList(Modules.UnderWriter.ToString());
                foreach (var permission in permisionList)
                {
                    claims.Add(new Claim("Permission", permission));
                }
            }

            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:SecretKey"]));
            var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);
            var jwtSecurityToken = new JwtSecurityToken(
                issuer: _configuration["JWT:ValidIssuer"],
                audience: _configuration["JWT:ValidAudience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(double.Parse(_configuration["JWT:DurationInHours"])),
                signingCredentials: signingCredentials);

            Console.WriteLine($"Local Time Now     : {DateTime.Now}");
            Console.WriteLine($"UTC Time Now       : {DateTime.UtcNow}");
            Console.WriteLine($"Token ValidTo (UTC): {jwtSecurityToken.ValidTo.ToUniversalTime()}");
            //Console.WriteLine($"Token ValidTo (Local): {jwtSecurityToken.ValidTo}");

            return jwtSecurityToken;
        }

        public async Task<LoginResponse> Login(LoginDto requestData)
        {
            var output = new LoginResponse();
            try
            {
                if (string.IsNullOrWhiteSpace(requestData.Email) || string.IsNullOrWhiteSpace(requestData.Password))
                {
                    output.Message = "Username and Password are required.";
                    return output;
                }

                var user = await _userManager.FindByEmailAsync(requestData.Email);
                if (user == null)
                {
                    output.Message = "Invalid username or password.";
                    return output;
                }

                if (!user.isActive)
                {
                    output.Message = "Your account is deactivated.";
                    return output;
                }
                var isPasswordValid = await _userManager.CheckPasswordAsync(user, requestData.Password);
                if (!isPasswordValid)
                {
                    output.Message = "Invalid username or password.";
                    return output;
                }
                if (!user.EmailConfirmed)
                {
                   // output.Message = "Must Verify Account";
                    output.EmailConfirmed = false;
                    output.Email = user.Email;
                    output.Id = user.Id;
                    output.Name = user.FirstName + " " + user.LastName;
                    output.UserName = user.UserName;
                    output.Password = requestData.Password;
                    return output;
                }
                output.EmailConfirmed = true;
                var jwtToken = await CreateJwtToken(user);

                output.Email = user.Email;
                output.Id = user.Id;
                output.token = new JwtSecurityTokenHandler().WriteToken(jwtToken);
                output.Name = user.FirstName + " " + user.LastName;
                output.UserName = user.UserName;
                //var cedent = await _unitOfWork.CedentService.Find(o => o.Email == user.Email);
                //if (cedent != null)
                //{
                //    output.CedentId = cedent.Id;
               // }
                //int? cedentId =  _unitOfWork.CedentService.Find(o=>o.Email == user.Email)?.Result.Id;

            }
            catch (Exception ex)
            {
                output.Message = $"An unexpected error occurred while processing your request. Error: {ex.InnerException?.Message ?? ex.Message}";
            }

            return output;
        }
        public async Task ForgotPassword(ForgotPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            // Only send to confirmed accounts
            if (user is not null && user.EmailConfirmed)
                await _verification.SendCodeAsync(user, CodePurpose.PasswordReset);

        }
        public async Task<ServiceResponse> ResetPassword(ResetPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user is null)
                return new ServiceResponse { Message = "Invalid or expired code." };

           var verifyResult = await _verification.VerifyAsync(new VerifyUserDto { Code = dto.Code, purpose = CodePurpose.PasswordReset, Email = user.Email });
            if(!verifyResult.ok)
                return new ServiceResponse { Message = verifyResult.error };

            // Identity enforces your password rules and updates the password hash
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, dto.NewPassword);

            if (!result.Succeeded)
                return new ServiceResponse
                {
                    Message = string.Join(" ", result.Errors.Select(e => e.Description))
                };

            return new();
        }
        public async Task<GetAllUsersResponse> GetAllUsers()
        {
            var output = new GetAllUsersResponse();
            try
            {
               /* var users = await GetAllAsync();
                foreach (var user in users)
                {
                    //output.users.Add(_mapper.Map<UserResponse>(user));
                }*/
            }
            catch (Exception ex)
            {
                output.Message = $"An unexpected error occurred while processing your request. Error: {ex.InnerException?.Message ?? ex.Message}";

            }
            return output;
        }
        public async Task<UserResponse> GetCustomerByIdAsync(string id)
        {
            var output = new UserResponse();
            try
            {
                var user = await Find(c => c.Id == id && c.isActive == true);
                if (user == null)
                {
                    output.Message = "Customer not found.";
                    return output;
                }
                // Map to CustomerResponseDTO
                //_mapper.Map(user, output);

                return output;
            }
            catch (Exception ex)
            {
                output.Message = $"An unexpected error occurred while processing your request. Error: {ex.InnerException?.Message ?? ex.Message}";
            }
            return output;
        }

        public async Task<List<GetAllUnderWriter>> GetAllUnderWriter()
        {
            return await _context.Users
                .AsNoTracking()
                .Where(o => o.Role == Roles.UnderWriter)
                .Select(o => new GetAllUnderWriter
                {
                    Name = o.FirstName + " " + o.LastName,
                    Id = o.Id
                })
                .ToListAsync();
        }



        public async Task<ServiceResponse> UpdateUserInfoAsync(UserUpdateDTO userUpdate)
        {
            var output = new ServiceResponse();
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {

                var customer = await Find(o => o.Id == userUpdate.UserId);
                if (customer == null)
                {
                    output.Message = "Customer not found.";
                    return output;
                }

                // Check if email is being updated to an existing one (exclude current user)
                if (customer.Email != userUpdate.Email 
                  //  &&
                    //await AnyAsync(c => c.Email == userUpdate.Email && c.Id != userUpdate.UserId)
                    
                    )
                {
                    output.Message = "Email is already in use.";
                    return output;
                }
                // Verify current password (required for security, especially if changing password or sensitive fields)
                var isPasswordValid = await _userManager.CheckPasswordAsync(customer, userUpdate.CurrentPassword);
                if (!isPasswordValid)
                {
                    output.Message = "Invalid Current Password.";
                    await transaction.RollbackAsync();
                    return output;
                }

                if (userUpdate.NewPassword != userUpdate.ConfirmNewPassword)
                {
                    output.Message = "New password and confirm password must match.";
                    return output;
                }

                if (!string.IsNullOrWhiteSpace(userUpdate.NewPassword) && !string.IsNullOrWhiteSpace(userUpdate.ConfirmNewPassword))
                {
                    // Use ChangePasswordAsync - it verifies current password again internally and handles hashing + security stamp
                    var changePasswordResult = await _userManager.ChangePasswordAsync(customer, userUpdate.CurrentPassword, userUpdate.NewPassword);

                    if (!changePasswordResult.Succeeded)
                    {
                        var errors = string.Join(", ", changePasswordResult.Errors.Select(e => e.Description));
                        output.Message = $"Password change failed: {errors}";
                        return output;
                    }

                }
                //_mapper.Map(userUpdate, customer);
                // Update the user (profile changes + any side effects from password change)
                var updateResult = await _userManager.UpdateAsync(customer);
                if (!updateResult.Succeeded)
                {
                    var errors = string.Join(", ", updateResult.Errors.Select(e => e.Description));
                    output.Message = $"Update failed: {errors}";
                    await transaction.RollbackAsync();
                    return output;
                }
                var currentRoles = await _userManager.GetRolesAsync(customer);
                if (currentRoles.Any())
                {
                    await _userManager.RemoveFromRolesAsync(customer, currentRoles);
                }
                string newRole = userUpdate.Role.ToString();
                if (!await _roleManager.RoleExistsAsync(newRole))
                {
                    await _roleManager.CreateAsync(new IdentityRole(newRole));
                }
                await _userManager.AddToRoleAsync(customer, userUpdate.Role.ToString());
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                // TODO: Log the exception properly (don't expose full details in production)
                output.Message = $"An unexpected error occurred while processing your request. Error: {ex.InnerException?.Message ?? ex.Message}";
                await transaction.RollbackAsync();
            }

            return output;
        }




        public async Task<ServiceResponse> Logout(string token, DateTime expiry)
        {
            var output = new ServiceResponse();

           // await _unitOfWork.TokenBlacklistService.BlacklistTokenAsync(token, expiry);
            return output;
        }


    }
}
