using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SME_Portal.Interfaces;

namespace SME_Portal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CensusController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public CensusController(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
        }

        [HttpGet("DownloadCensusList")]
        [AllowAnonymous]
        public async Task<IActionResult> DownloadCensusList(string PolicyCode)
        {
            var file = await _unitOfWork.CensusService.DownloadCensusList(PolicyCode);
            return File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Census {PolicyCode}.xlsx");

        }

        [HttpGet("GetCensusList")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCensusList(string PolicyCode)
        {
            var response = await _unitOfWork.CensusService.GetCensusList(PolicyCode);
            return Ok(response);

        }
    }
}
