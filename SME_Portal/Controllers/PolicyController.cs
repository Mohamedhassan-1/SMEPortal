using Azure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using SME_Portal.Dtos.Policy;
using SME_Portal.Filters;
using SME_Portal.Interfaces;
using SME_Portal.Models.Enums;

namespace SME_Portal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PolicyController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        public PolicyController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpPut("UpdatePolicyConfirmation")]
        [Authorize(Permissions.Broker.Update)]
        public async Task<IActionResult> UpdatePolicyConfirmation([FromBody] UpdatePolicyConfirmationDto UpdatePolicyConfirmation)
        {
            var response = await _unitOfWork.PolicyServices.UpdatePolicyConfirmation(UpdatePolicyConfirmation);
            return string.IsNullOrEmpty(response.Message)
            ?
            Ok(response)
            :
            BadRequest(response.Message);
        }
        

        [HttpPost("AddNewPolicyConfirmation")]
        [Authorize(Permissions.Broker.Add)]
        public async Task<IActionResult> AddNewPolicyConfirmation([FromBody] AddNewPolicyConfirmationDto addNewPolicy)
        {
            var response = await _unitOfWork.PolicyServices.AddNewPolicyConfirmation(addNewPolicy);
            return string.IsNullOrEmpty(response.Message)
            ? 
            Ok(response)
            : 
            BadRequest(response.Message);
        }

        [HttpPost("AddFilesInPolicy")]
        [Authorize(Permissions.Broker.Add)]
        public async Task<IActionResult> AddFilesInPolicy([FromForm]AddFilesInPolicy Files)
        {
            var response = await _unitOfWork.PolicyServices.AddFilesInPolicy(Files);
            return string.IsNullOrEmpty(response.Message)
            ?
            Ok()
            :
            BadRequest(response.Message);
        }

        [HttpGet("GetPolicyDetails")]
        [Authorize(Permissions.CommonPermissionBetweenBrokerAndUnderWriter.ViewPolicyDetails)]
        [AllowAnonymous]
        public async Task<IActionResult> GetPolicyDetails(int policyId)
        {
            var response = await _unitOfWork.PolicyServices.GetPolicyDetails(policyId);
            return Ok(response);
        }

        [HttpPut("ChangeStatusOfPolicy")]
        [Authorize(Permissions.UnderWriter.View)]
        public async Task<IActionResult> ChangeStatusOfPolicy(int policyId, PolicyStatus status)
        {
            var response = await _unitOfWork.PolicyServices.ChangeStatusOfPolicy(policyId, status);
            return Ok(response);
        }

        [HttpGet("GetAllPolicies")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllPolicies()
        {
            var response = await _unitOfWork.PolicyServices.GetAllPolicies();
            return Ok(response);
        }

        [HttpGet("DownLoadFile")]
        [AllowAnonymous]
        public async Task<IActionResult> DownLoadFile(int fileId)
        {
            var file = await _unitOfWork.PolicyServices.DownLoadFile(fileId);

            if (file == null || file.Data.Length == 0)
                return NotFound("File not found.");

            return File(file.Data, file.ContentType, file.FileName);
        }

        [HttpPost("AssignUnderWriterToPolicy")]
        [AllowAnonymous]
        public async Task<IActionResult> AssignUnderWriterToPolicy(string UserId , int policyId)
        {
            var response = await _unitOfWork.PolicyServices.AssignUnderWriterToPolicy(UserId, policyId);

          return string.IsNullOrEmpty(response.Message)
          ?
          Ok()
          :
          BadRequest(response.Message);
        }

        [HttpPost("Resubmit")]
        [Authorize(Permissions.Broker.Resubmit)]
        public async Task<IActionResult> Resubmit([FromForm] ResubmitDto resubmit)
        {
            var response = await _unitOfWork.PolicyServices.Resubmit(resubmit);

            return string.IsNullOrEmpty(response.Message)
            ?
            Ok()
            :
            BadRequest(response.Message);
        }


    }
}
