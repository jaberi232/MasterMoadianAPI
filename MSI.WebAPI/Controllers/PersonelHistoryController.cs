using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MSI.Application.Common;
using MSI.Application.Interfaces;
using MSI.Domain.DTOs.Personels;

namespace MSI.WebAPI.Controllers
{
    [Route("api/[Controller]/[Action]")]
    [ApiController]
    public class PersonelHistoryController : ControllerBase
    {
        #region Constructor

        private readonly IPersonelHistoryService _personelHistoryService;
        public PersonelHistoryController(IPersonelHistoryService personelHistoryService)
        {
            _personelHistoryService = personelHistoryService;
        }
        #endregion
        #region Token
        [HttpPost]
        public async Task<IActionResult> GetToken(string UserName, string Password)
        {
            //await _personelHistoryService.GetTokenAsync();
            return Ok();
        }
        #endregion

        #region SyncPersonels

        [HttpPost]
        public async Task<IActionResult> SyncPersonelsInformation(string DpCode)
        {
            try
            {
                await _personelHistoryService.GetEmployeeInformationAsync(DpCode);

                return Ok(ApiResponse<string>.Success(null, "Sync completed"));
            }
            catch (BusinessException ex)
            {
                return BadRequest(ApiResponse<string>.Failure(400,ex.Message,new List<string> { ex.Message }));
            }
            catch (Exception eex)
            {
                return BadRequest(ApiResponse<string>.Failure(500, eex.Message, new List<string> { eex.Message }));
            }
        }

        [HttpPost]
        public async Task<IActionResult> SyncPersonelsGroup()
        {
            await _personelHistoryService.GetEmployeeSpecGroupAsync();
            return Ok(ApiResponse<string>.Success(null, "Sync completed"));
        }

        [HttpPost]
        public async Task<IActionResult> SyncPersonel(string DpCode)
        {
            await _personelHistoryService.GetEmployeeSpecAsync(DpCode);
            return Ok(ApiResponse<string>.Success(null, "Sync completed"));
        }

        [HttpPost]
        public async Task<IActionResult> SyncImage(string DpCode)
        {
            await _personelHistoryService.GetEmployeeImageAsync(DpCode);
            return Ok(ApiResponse<string>.Success(null, "Sync completed"));
        }

        [HttpPost]
        public async Task<IActionResult> SyncSignature(string DpCode)
        {
            await _personelHistoryService.GetEmployeeSignatureAsync(DpCode);
            return Ok(ApiResponse<string>.Success(null, "Sync completed"));
        }

        [HttpPost]
        public async Task<IActionResult> SyncPersonelsGroupMock()
        {
            await _personelHistoryService.GetEmployeeSpecGroupAsyncMock();
            return Ok(ApiResponse<string>.Success(null, "Sync completed"));
        }

        [HttpPost]
        public async Task<IActionResult> SyncImageMock(string DpCode)
        {
            await _personelHistoryService.GetEmployeeImageAsyncMock(DpCode);
            return Ok(ApiResponse<string>.Success(null, "Sync completed"));
        }

        [HttpPost]
        public async Task<IActionResult> SyncSignatureMock(string DpCode)
        {
            await _personelHistoryService.GetEmployeeSignatureAsyncMock(DpCode);
            return Ok(ApiResponse<string>.Success(null, "Sync completed"));
        }

        #endregion


    }
}
