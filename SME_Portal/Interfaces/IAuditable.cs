namespace SME_Portal.Interfaces
{
    public interface IAuditable
    {
        DateTime? CreatedAt { get; set; }
        string? CreatedBy { get; set; }
    }
}
