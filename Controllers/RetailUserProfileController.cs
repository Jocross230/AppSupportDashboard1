using AppSupportDashboard1.Interface;
using AppSupportDashboard1.Model.DTOs;
using AppSupportDashboard1.RepositoryLayer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;




namespace AppSupportDashboard1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RetailUserProfileController : ControllerBase
    {
        private readonly IRetailUserProfileService _svc;
        private readonly IUserAccountService _service;
        private readonly ITokenService _token;
        private readonly IAccountService _Acc;
        private readonly IRexceptionLimitService _limit;
        private readonly ILogger<RetailUserProfileController> _log;

        public RetailUserProfileController(IRetailUserProfileService svc, 
            ILogger<RetailUserProfileController> log,IRexceptionLimitService limit, ITokenService token, IUserAccountService service)
        {
            _service = service;
            _token = token;
            _limit = limit;
            _svc = svc;
            _log = log;
        }

        
        [HttpPost("Fixing-Limit(reset-profile")]
        public async Task<IActionResult> ResetProfile([FromBody] RetailUserResetDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.AccountNumber))
            {
                _log.LogWarning("ResetProfile called with empty account number.");
                return BadRequest(new QueryResultDto { Success = false, Message = "AccountNumber is required." });
            }

            var result = await _svc.ResetProfileAsync(request);

            if (!result.Success)
            {
                _log.LogWarning("ResetProfile failed for AccountNumber={AccountNumber}: {Message}", request.AccountNumber, result.Message);
                return BadRequest(result);
            }

            _log.LogInformation("ResetProfile succeeded for AccountNumber={AccountNumber}", request.AccountNumber);
            return Ok(result);
        }
        [HttpPost("Unregistered-Device(reset-device)")]
        [SwaggerOperation(OperationId = "RetailUser_ResetDevice", Summary = "Reset device for a retail user by account number")]
        public async Task<IActionResult> ResetDevice([FromBody] RetailUserResetDto request)
        {
            var result = await _svc.ResetDeviceAsync(request);
            return result.Success ? Ok(result) : BadRequest(result);
        }
        
        [HttpPost("Update-User-Profile")]
        [ProducesResponseType(typeof(QueryResultDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(QueryResultDto), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateProfile([FromBody] RetailUserProfileUpdateDto request)
        {
            var result = await _svc.UpdateProfileAsync(request);

            if (!result.Success)
            {
                _log.LogWarning("UpdateProfile failed for AccountNumber={AccountNumber}: {Message}",
                    request.AccountNumber, result.Message);
                return BadRequest(result);
            }

            _log.LogInformation("UpdateProfile succeeded for AccountNumber={AccountNumber}",
                request.AccountNumber);

            return Ok(result);
        }
        [HttpPost("Update-User-Account")]
        [ProducesResponseType(typeof(QueryResultDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(QueryResultDto), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateAccount([FromBody] RetailUserAccountUpdateDto request)
        {
            var result = await _service.UpdateAccountAsync(request);

            if (!result.Success)
            {
                _log.LogWarning("UpdateAccount failed for AccountNumber={AccountNumber}: {Message}",
                    request.AccountNumber, result.Message);
                return BadRequest(result);
            }

            _log.LogInformation("UpdateAccount succeeded for AccountNumber={AccountNumber}",
                request.AccountNumber);

            return Ok(result);
        }
        [HttpPost("Delete-by-Account")]
        public async Task<IActionResult> DeleteByAccount([FromBody] TokenDeleteDto request)
        {
            var result = await _token.DeleteTokenByAccountAsync(request.Account);

            if (!result.Success)
            {
                _log.LogWarning("DeleteByAccount failed for {Account}: {Message}", request.Account, result.Message);
                return BadRequest(result);
            }

            _log.LogInformation("Deleted token(s) for account {Account}", request.Account);
            return Ok(result);
        }

        [HttpPost("Reset-Trycount")]
        public async Task<IActionResult> ResetTryCount([FromBody] TokenResetDto request)
        {
            var result = await _token.ResetTryCountAsync(request.Account!, request.Username);

            if (!result.Success)
            {
                _log.LogWarning("ResetTryCount failed for Account={Account}, Username={Username}: {Message}",
                    request.Account, request.Username, result.Message);
                return BadRequest(result);
            }

            _log.LogInformation("ResetTryCount succeeded for Account={Account}, Username={Username}",
                request.Account, request.Username);
            return Ok(result);
        }
        [HttpPost("Update-Limit")]
        [ProducesResponseType(typeof(QueryResultDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(QueryResultDto), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateLimit([FromBody] RexceptionLimitUpdateDto request)
        {
            if (request == null)
                return BadRequest(new QueryResultDto { Success = false, Message = "Request cannot be null." });

            if (string.IsNullOrWhiteSpace(request.Username))
                return BadRequest(new QueryResultDto { Success = false, Message = "Username is required." });

            var result = await _limit.UpdateLimitAsync(request);

            if (result == null)
            {
                _log.LogError("UpdateLimit returned null for Username={Username}", request.Username);
                return StatusCode(500, new QueryResultDto { Success = false, Message = "Internal server error." });
            }

            if (!result.Success)
            {
                _log.LogWarning("UpdateLimit failed for Username={Username}: {Message}", request.Username, result.Message);
                return BadRequest(result);
            }

            _log.LogInformation("UpdateLimit succeeded for Username={Username}", request.Username);
            return Ok(result);
        }
        [HttpPost("Disable-Account")]
        public async Task<IActionResult> DisableAccount([FromBody] AccountDisableDto request)
        {
            var result = await _Acc.DisableAccountAsync(request);

            if (!result.Success)
            {
                _log.LogWarning("DisableAccount failed for CusNum={CusNum}, Username={Username}: {Message}",
                    request.accountnumber, request.Username, result.Message);
                return BadRequest(result);
            }

            _log.LogInformation("DisableAccount succeeded for CusNum={CusNum}, Username={Username}",
                request.accountnumber, request.Username);
            return Ok(result);
        }
        [HttpPost("Enable_Account")]
        public async Task<IActionResult> EnableAccount([FromBody] RetailUserResetDto request)
        {
            var result = await _Acc.EnableAccountAsync(request.AccountNumber);

            if (!result.Success)
            {
                _log.LogWarning("EnableAccount failed for AccountNumber={AccountNumber}: {Message}",
                    request.AccountNumber, result.Message);
                return BadRequest(result);
            }

            _log.LogInformation("EnableAccount succeeded for AccountNumber={AccountNumber}", request.AccountNumber);
            return Ok(result);
        }
        [HttpPost("Reset-Tries")]
        public async Task<IActionResult> ResetTries([FromBody] RetailUserResetDto request)
        {
            var result = await _svc.ResetTriesAsync(request);
            return Ok(result);
        }


    }
}
