using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace FDE1.Controllers
{
    [RoutePrefix("api/performance")]
    public class PerformanceController : ApiController
    {
        private readonly IPerformanceService _service;

        public PerformanceController(IPerformanceService service)
        {
            _service = service;
        }

        [HttpPost]
        [Route("daily-return")]
        public async Task<IHttpActionResult> PostDailyReturn([FromBody] PerformanceRequestDto request)
        {
            var result = await _service.ProcessDailyReturnAsync(request);
            if (result.Status == "INVALID_INPUT")
                return BadRequest(string.Join("; ", result.Reasons));
            return Ok(result);
        }
    }
}
