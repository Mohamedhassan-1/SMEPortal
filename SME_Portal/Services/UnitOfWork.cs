using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using SME_Portal.Data;
using SME_Portal.Interfaces;
using SME_Portal.Models;
using System.Net.Http;
using System.Security;

namespace SME_Portal.Services
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly IMemoryCache _cache;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public IPolicyServices PolicyServices { get; private set; }
        public IAuthService AuthService { get; private set; }
        public SME_Portal.Interfaces.IPermission PermissionService { get; private set; }

        public IClient ClientService { get; private set; }

        public IEndorsement EndorsementService { get; private set; }
        

        public IUserResolverService UserResolverService { get; private set; }
        public ICensus CensusService { get; private set; }

        public IUnderWriterServices UnderWriterServices { get; private set; }

        public IMessageServices MessageServices { get; private set; }

        public IEmailVerificationService EmailVerificationService { get; private set; }

        public IEmailSender EmailSenderService { get; private set; }

        public UnitOfWork(ApplicationDbContext applicationDbContext, UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager, IConfiguration configuration, IMemoryCache cache, IHttpContextAccessor httpClientFactory)
        {
            _context = applicationDbContext;
            this._userManager = userManager;
            this._roleManager = roleManager;
            _configuration = configuration;
            _cache = cache;
            _httpContextAccessor = httpClientFactory;

            PolicyServices = new PolicyServices(_context, this, _cache, _httpContextAccessor);
          
            PermissionService = new PermissionService(_context, this, userManager, roleManager, _configuration);
            ClientService = new ClientService(_context, this, _cache);
            EndorsementService = new EndorsementService(_context, this, _cache, _httpContextAccessor);
            UserResolverService = new UserResolverService(_httpContextAccessor, userManager, _context);
            CensusService = new CensusService(_context, this, _cache);
            UnderWriterServices = new UnderWriterServices(_context, this, _cache);
            MessageServices = new MessageServices(_context, this, _cache);
            EmailSenderService = new SmtpEmailSender(configuration);
            EmailVerificationService = new EmailVerificationService(_context, EmailSenderService, configuration);
            AuthService = new AuthService(_context, this, userManager, roleManager, _configuration, _cache, EmailVerificationService);
        }

        

        public void Dispose()
        {
            _context.Dispose();
        }


    }


}
