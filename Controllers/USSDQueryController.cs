/*using AppSupportDashboard1.Model.DTOs;
using AppSupportDashboard1.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AppSupportDashboard1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class USSDQueryController : ControllerBase
    {
        private readonly IQueryService _svc;

        public USSDQueryController(IQueryService svc)
        {
            _svc = svc;
        }

        [HttpPost]
        public async Task<IActionResult> Query([FromBody] QueryRequestDto request)
        {
            var result = await _svc.QueryAsync(request);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
*/