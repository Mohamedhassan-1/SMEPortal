using SME_Portal.Dtos.Policy;
using SME_Portal.Models;
using SME_Portal.Models.Enums;

namespace SME_Portal.Interfaces
{
    public interface IPolicyServices
    {
        Task<AddPolicyConfirmationResponse> AddNewPolicyConfirmation(AddNewPolicyConfirmationDto addNewPolicy);
        Task<AddFilesInPolicyResponse> AddFilesInPolicy(AddFilesInPolicy Files);
        Task<List<GetAllPoliciesResponse>> GetAllPolicies();
        Task<PolicyFileDownloadDto> DownLoadFile(int fileId);
        Task<PolicyDetails> GetPolicyDetails(int policyId);
        Task<ChangeStatusOfPolicyResponse> ChangeStatusOfPolicy(int policyId, PolicyStatus status);
        Task<AssignUnderWriterToPolicyResponse> AssignUnderWriterToPolicy(string UserId, int policyId);
        Task<UpdatePolicyConfirmationResponse> UpdatePolicyConfirmation(UpdatePolicyConfirmationDto updatePolicy);
        Task<ResubmitResponse> Resubmit(ResubmitDto resubmit);
        List<string> GetAllCategories(string QuotedCategories);
        Task<List<Policy>> GetPoliciesCached();
        void InvalidatePoliciesCache();
    }
}
