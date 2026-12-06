namespace SME_Portal.Interfaces
{
    public interface IUserResolverService
    {
        Task<string> GetUserId();
    }
}
