using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SME_Portal.Dtos.Endorsement;
using SME_Portal.Dtos.Policy;
using SME_Portal.Filters;
using SME_Portal.Interfaces;
using SME_Portal.Models.Enums;

namespace SME_Portal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EndorsementController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        public EndorsementController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpPost("AddEndorsement")]
        [Authorize(Permissions.Broker.Add)]
        public async Task<IActionResult> AddEndorsement(AddEndorsementDto addEndorsement)
        {
            var response = await _unitOfWork.EndorsementService.AddEndorsement(addEndorsement);
            return string.IsNullOrEmpty(response.Message)
            ?
            Ok(response)
            :
            BadRequest(response.Message);
        }

        [HttpPost("RemoveEndorsement")]
        [Authorize(Permissions.Broker.Add)]
        public async Task<IActionResult> RemoveEndorsement(RemoveEndorsementDto removeEndorsement)
        {
            var response = await _unitOfWork.EndorsementService.RemoveEndorsement(removeEndorsement);
            return string.IsNullOrEmpty(response.Message)
            ?
            Ok(response)
            :
            BadRequest(response.Message);
        }

        [HttpGet("GetEndorsementRequests")]
        public async Task<IActionResult> GetEndorsementRequests()
        {
            var response = await _unitOfWork.EndorsementService.GetEndorsementRequests();
            return Ok(response);
        }

        [HttpGet("GetEndorsementDetails")]
        public async Task<IActionResult> GetEndorsementDetails(int EndorsementId)
        {
            var response = await _unitOfWork.EndorsementService.GetEndorsementDetails(EndorsementId);
            return string.IsNullOrEmpty(response.Message)
            ?
            Ok(response)
            :
            BadRequest(response.Message);
        }

        [HttpPut("ChangeStatusOfEndorsement")]
        [Authorize(Permissions.UnderWriter.Update)]
        public async Task<IActionResult> ChangeStatusOfEndorsement(int EndorsementId, EndrosmentStatus status)
        {
            var response = await _unitOfWork.EndorsementService.ChangeStatusOfEndorsement(EndorsementId, status);
            return string.IsNullOrEmpty(response.Message)
           ?
           Ok(response)
           :
           BadRequest(response.Message);
        }

        [HttpPost("AssignUnderWriterToEndrosment")]
        [AllowAnonymous]
        public async Task<IActionResult> AssignUnderWriterToEndrosment(string UserId, int EndorsementId)
        {
            var response = await _unitOfWork.EndorsementService.AssignUnderWriterToEndrosment(UserId, EndorsementId);

            return string.IsNullOrEmpty(response.Message)
            ?
            Ok()
            :
            BadRequest(response.Message);
        }

        [HttpPost("Resubmit")]
        //[Authorize(Permissions.UnderWriter.Resubmit)]
        public async Task<IActionResult> Resubmit([FromForm] ResubmitEndroDto resubmit)
        {
            var response = await _unitOfWork.EndorsementService.Resubmit(resubmit);

            return string.IsNullOrEmpty(response.Message)
            ?
            Ok()
            :
            BadRequest(response.Message);
        }

    }
}
