using SME_Portal.Models;
using System.Security;

namespace SME_Portal.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IPolicyServices PolicyServices { get; }
        IAuthService AuthService { get;  }
        IPermission PermissionService { get; }
        IClient ClientService { get; }
        IEndorsement EndorsementService { get; }
        IUserResolverService UserResolverService { get; }
        ICensus CensusService { get; }
        IUnderWriterServices UnderWriterServices { get; }
        IMessageServices MessageServices { get; }
        IEmailVerificationService EmailVerificationService { get; }
        IEmailSender EmailSenderService { get; }
    }
}
