using SME_Portal.Dtos.Permissions;

namespace SME_Portal.Interfaces
{
    public interface IPermission
    {
        Task<GetAllPermissionsResponse> GetAllPermissions();
        Task<ChangePermissionResponse> ChangePermissions(ChangePermissionDto changePermissionDto);
    }
}
