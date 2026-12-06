using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using SME_Portal.Data;
using SME_Portal.Interfaces;
using SME_Portal.Models;
using System.Security.Claims;
using static SME_Portal.Filters.Permissions;

namespace SME_Portal.Services
{
    public class UserResolverService : IUserResolverService
    {
        private readonly IHttpContextAccessor _httpContext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _Cache;

        public UserResolverService(IHttpContextAccessor httpContext, UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _httpContext = httpContext;
            _userManager = userManager;
            _context = context;

        }

        public async Task<string> GetUserId()
        {
            string userId = "";
            var con = _httpContext.HttpContext;
            if (con == null)
            {
                return string.Empty;
            }
            else
            {
                var user = _httpContext.HttpContext.User;

                if (user == null)
                {
                    return string.Empty;
                }
                else
                {
                    var userData = user.Claims.FirstOrDefault(c => c.Type == "userId");
                    userId = "";
                    if (userData != null)
                    {
                        userId = userData.Value;
                        return userId;
                    }
                    else
                    {

                        userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                        return userId;

                    }
                }
            }




        }

       

       
       

    }

}
