namespace SME_Portal.Interfaces
{
    public interface IHasCreationAudit
    {
        DateTime CreatedAt { get; set; }
        string? CreatedBy { get; set; }
    }
}
