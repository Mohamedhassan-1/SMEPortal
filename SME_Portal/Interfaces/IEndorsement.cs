using SME_Portal.Dtos.Endorsement;
using SME_Portal.Dtos.Policy;
using SME_Portal.Models.Enums;

namespace SME_Portal.Interfaces
{
    public interface IEndorsement
    {
        Task<AddEndorsementResponse> AddEndorsement(AddEndorsementDto addEndorsement);
        Task<RemoveEndorsementResponse> RemoveEndorsement(RemoveEndorsementDto removeEndorsement);
        Task<List<EndorsementRequestsDto>> GetEndorsementRequests();
        Task<EndorsementDetailsDto> GetEndorsementDetails(int EndorsementId);
        Task<ChangeStatusOfEndrosmentResponse> ChangeStatusOfEndorsement(int EndorsementId, EndrosmentStatus status);
        Task<AssignUnderWriterToEndrosmentResponse> AssignUnderWriterToEndrosment(string userId, int EndorsementId);
        Task<ResubmitEndroResponse> Resubmit(ResubmitEndroDto resubmit);
    }
}
