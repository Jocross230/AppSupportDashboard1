/*using AppSupportDashboard1.Interface;
using AppSupportDashboard1.Model.DTOs;
using AppSupportDashboard1.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AppSupportDashboard1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoralPayController : ControllerBase
    {
        private readonly IQueryService _service;

        public CoralPayController(IQueryService service)
        {
            _service = service;
        }

        [HttpPost("query")]
        public async Task<IActionResult> Query([FromBody] QueryRequestDto request)
        {
            var result = await _service.QueryAsync(request);
            return Ok(result);
        }
    }
}
*/