using Microsoft.AspNetCore.Identity;
using SME_Portal.Data;
using SME_Portal.Dtos.User;
using SME_Portal.Filters;
using SME_Portal.Interfaces;
using SME_Portal.Models;
using SME_Portal.Models.Enums;
using System.Data;
using System.Reflection;
using System.Security.Claims;

namespace SME_Portal.Seeds
{
    public static class SeedData
    {
        public static async Task RunAll(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await SeedRolesAsync(roleManager);

            await SeedAdminUserAsync(unitOfWork, userManager);
           // await SeedBrokerUserAsync(unitOfWork, userManager);
            //await SeedUnderWriterUserAsync(unitOfWork, userManager);
        }

        private static async Task SeedUnderWriterUserAsync(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            try
            {
                const string adminEmail = "UnderWriter@Yildiz";
                const string adminPassword = "Yildiz@123";

                // Check if admin already exists
                var existingAdmin = await userManager.FindByEmailAsync(adminEmail);
                if (existingAdmin != null)
                    return;   // Already seeded

                var registerDto = new RegisterDto
                {
                    FirstName = "UnderWriter",
                    LastName = "Yildiz",
                    //UserName = "UnderWriter@Yildiz",
                    Email = adminEmail,
                    Password = adminPassword,
                    Gender = "Male",
                    PhoneNumber = "0104878102",
                    Role = Roles.UnderWriter,
                    DateOfBirth = Convert.ToDateTime("2017-01-01")
                };

                // Use your existing authService to register (recommended)
                await unitOfWork.AuthService.Register(registerDto,IsSeed : true);   // Note: Make sure Register is async

                Console.WriteLine("Broker user seeded successfully.");
            }
            catch (Exception ex)
            {
                var message = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
            }
        }


        private static async Task SeedBrokerUserAsync(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            try
            {
                const string adminEmail = "Broker@Yildiz";
                const string adminPassword = "Yildiz@123";

                // Check if admin already exists
                var existingAdmin = await userManager.FindByEmailAsync(adminEmail);
                if (existingAdmin != null)
                    return;   // Already seeded

                var registerDto = new RegisterDto
                {
                    FirstName = "Broker",
                    LastName = "Yildiz",
                    //UserName = "Broker@Yildiz",
                    Email = adminEmail,
                    Password = adminPassword,
                    Gender = "Male",
                    PhoneNumber = "0104478102",
                    Role = Roles.Broker,
                    DateOfBirth = Convert.ToDateTime("2017-01-01")
                    
                };

                // Use your existing authService to register (recommended)
                await unitOfWork.AuthService.Register(registerDto, IsSeed: true);   // Note: Make sure Register is async

                Console.WriteLine("Broker user seeded successfully.");
            }
            catch (Exception ex)
            {
                var message = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
            }
        }



        private static async Task SeedAdminUserAsync(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            try
            {
                const string adminEmail = "admin@Yildiz";
                const string adminPassword = "Yildiz@123";

                // Check if admin already exists
                var existingAdmin = await userManager.FindByEmailAsync(adminEmail);
                if (existingAdmin != null)
                    return;   // Already seeded

                var registerDto = new RegisterDto
                {
                    FirstName = "admin",
                    LastName = "Yildiz",
                    //UserName = "admin@Yildiz",
                    Email = adminEmail,
                    Password = adminPassword,
                    Gender = "Male",
                    PhoneNumber = "01041478102",
                    Role = Roles.Admin,
                    DateOfBirth = Convert.ToDateTime("2017-01-01")
                };

                // Use your existing authService to register (recommended)
                await unitOfWork.AuthService.Register(registerDto, IsSeed: true);   // Note: Make sure Register is async

                Console.WriteLine("Admin user seeded successfully.");
            }
            catch(Exception ex)
            {
                var message = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
            }
        }

       
        
        public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            if (!roleManager.Roles.Any())
            {
                var modules = Enum.GetValues(typeof(Modules));
                foreach (var module in modules)
                {
                    await roleManager.CreateAsync(new IdentityRole(module.ToString()));
                    await SeedClaimsForRole(roleManager, module.ToString());
                }
                /*await roleManager.CreateAsync(new IdentityRole("Admin"));
                await SeedClaimsForRole(roleManager, "Admin");
                await roleManager.CreateAsync(new IdentityRole("Broker"));
                await SeedClaimsForRole(roleManager, "Broker");
                await roleManager.CreateAsync(new IdentityRole("UnderWriter"));
                await SeedClaimsForRole(roleManager, "UnderWriter");*/
                
            }
            // this line to updtae peremiions
            //await SeedClaimsForRole(roleManager, "Admin");
        }
        private static async Task SeedClaimsForRole(this RoleManager<IdentityRole> roleManager, string roleName)
        {
            var role = await roleManager.FindByNameAsync(roleName);

            if (role != null && role.Name == "Admin")
            {
                var modules = Enum.GetValues(typeof(Modules));
                foreach (var module in modules)
                {
                    await AddPermissionClaims(roleManager, role, module.ToString());
                }
            }
            else if (role != null )
            {
                await AddPermissionClaims(roleManager, role, roleName);
            }
        }
        private static async Task AddPermissionClaims(this RoleManager<IdentityRole> roleManager, IdentityRole role, string module)
        {
            var allClaims = await roleManager.GetClaimsAsync(role);
            var allPermissions = Permissions.GeneratePermissionsList(module);

            foreach (var permission in allPermissions)
            {
                if (!allClaims.Any(c => c.Type == "Permission" && c.Value == permission))
                    await roleManager.AddClaimAsync(role, new Claim("Permission", permission));
            }
        }

       
    }


}
