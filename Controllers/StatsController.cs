using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  public class StatsController : ControllerBase
  {
    private readonly IEndpointCounterService _counterService;

    public StatsController(IEndpointCounterService counterService)
    {
      _counterService = counterService;
    }

    // GET: api/stats
    [HttpGet]
    public ActionResult<Dictionary<string, int>> GetAllStats()
    {
      return Ok(_counterService.GetAllCounts());
    }

    // GET: api/stats/endpoint?path=/api/users&method=GET
    [HttpGet("endpoint")]
    public ActionResult<int> GetEndpointCount([FromQuery] string path, [FromQuery] string method = "GET")
    {
      return Ok(_counterService.GetCount(path, method));
    }

    // POST: api/stats/reset
    [HttpPost("reset")]
    public IActionResult ResetStats()
    {
      _counterService.Reset();
      return Ok(new { message = "Stats have been reset" });
    }
  }
}
