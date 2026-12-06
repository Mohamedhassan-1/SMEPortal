namespace SME_Portal.Dtos.Permissions
{
    public class ChangePermissionDto
    {
        public string userId {  get; set; }
        public List<string> permissions { get; set; }
    }
}
