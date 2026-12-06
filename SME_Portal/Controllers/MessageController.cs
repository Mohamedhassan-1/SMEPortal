using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SME_Portal.Dtos.Messages;
using SME_Portal.Filters;
using SME_Portal.Interfaces;

namespace SME_Portal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessageController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        public MessageController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpPost("SendMessage")]
        [Authorize(Permissions.CommonPermissionBetweenBrokerAndUnderWriter.AddMessage)]
        public async Task<IActionResult> SendMessage(SendMessageDtol sendMessage)
        {
            var response = await _unitOfWork.MessageServices.SendMessage(sendMessage);
            return string.IsNullOrEmpty(response.Message)
            ?
            Ok(response)
            :
            BadRequest(response.Message);
        }

        [HttpGet("GetAttachFile")]
        [Authorize(Permissions.CommonPermissionBetweenBrokerAndUnderWriter.GetAttachFile)]
        public async Task<IActionResult> GetAttachFile(int MessageId)
        {
            var file = await _unitOfWork.MessageServices.GetAttachFile(MessageId);

            if (file == null || file.Data.Length == 0)
                return NotFound("File not found.");

            return File(file.Data, file.ContentType, file.FileName);
        }
    }
}
