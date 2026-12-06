using Microsoft.AspNetCore.Identity;
using SME_Portal.Data;
using SME_Portal.Dtos.Permissions;
using SME_Portal.Filters;
using SME_Portal.Interfaces;
using SME_Portal.Models;
using System.Security.Claims;

namespace SME_Portal.Services
{
    public class PermissionService : SME_Portal.Interfaces.IPermission
    {
        private readonly ApplicationDbContext _context;
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;
        public PermissionService(ApplicationDbContext context, IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager, IConfiguration configuration)
        {
            _context = context;
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
        }
        public async Task<GetAllPermissionsResponse> GetAllPermissions()
        {
            var output = new GetAllPermissionsResponse();
            output.Permissions = Permissions.GenerateAllPermissions();
            return output;
        }
        public async Task<ChangePermissionResponse> ChangePermissions(ChangePermissionDto changePermissionDto)
        {
            var output = new ChangePermissionResponse();
            var user = await _userManager.FindByIdAsync(changePermissionDto.userId);
            if (user is null)
            {
                output.Message = "InValid User.";
                return output;
            }
            var Claims = await _userManager.GetClaimsAsync(user);
            Claims = Claims.Where(o => o.Type == "Permission").ToList();
            foreach (var claim in Claims)
            {
                await _userManager.RemoveClaimAsync(user, claim);
            }
            foreach (var item in changePermissionDto.permissions)
            {

                await _userManager.AddClaimAsync(user, new Claim("Permission", item));
            }
            return output;
        }
    }


}
