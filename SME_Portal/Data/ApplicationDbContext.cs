using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using SME_Portal.Models;
using SME_Portal.Models.Enums;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

namespace SME_Portal.Data
{
    public class ApplicationDbContext: IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
            this.Database.SetCommandTimeout(4000);
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Census>()
            .HasQueryFilter(c => !c.IsDeleted /*&& c.Status == EndrosmentStatus.Approved*/ );
          

            builder.Entity<IdentityRoleClaim<string>>(b =>
            {
                b.ToTable("RoleClaims");
            });

            builder.Entity<IdentityRole>(b =>
            {
                b.ToTable("Roles");
            });

            builder.Entity<IdentityUserClaim<string>>(b =>
            {
                b.ToTable("UserClaims");
            });

            builder.Entity<IdentityUserLogin<string>>(b =>
            {
                b.ToTable("UserLogins");
            });

            builder.Entity<IdentityUserRole<string>>(b =>
            {
                b.ToTable("UserRoles");
            });

            builder.Entity<IdentityUserToken<string>>(b =>
            {
                b.ToTable("UserTokens");
            });

            builder.Entity<ApplicationUser>(b =>
            {
                b.ToTable("Users");
            });

          
        }
   
        public DbSet<Policy>Policies { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<QuotedCategories> QuotedCategories { get; set; }
        public DbSet<Census> Census { get; set; }
        public DbSet<PolicyFiles> PolicyFiles { get; set; }
        public DbSet<Endorsement> Endorsements { get; set; }
        public DbSet<MessagesOfPolices> MessagesOfPolices { get; set; }
        public DbSet<ApplicationUser> Users { get; set; }
        public DbSet<EmailVerificationCode> EmailVerificationCodes  { get; set; }
    }
}
