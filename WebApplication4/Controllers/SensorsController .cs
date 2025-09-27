using Microsoft.AspNetCore.Mvc;
using WebApplication4.Services;

namespace WebApplication4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SensorsController : ControllerBase
    {
        private readonly ISensorService _svc;
        private readonly ILogger<SensorsController> _logger;

        public SensorsController(ISensorService svc, ILogger<SensorsController> logger)
        {
            _svc = svc;
            _logger = logger;
        }

        // GET /api/sensors
        [HttpGet]
        public IActionResult GetAll()
        {
            var sensors = _svc.GetAllSensors();
            return Ok(sensors);
        }

        // GET /api/sensors/{id}/latest
        [HttpGet("{id:guid}/latest")]
        public IActionResult GetLatest(Guid id)
        {
            var latest = _svc.GetLatestData(id);
            if (latest == null) return NotFound(new { message = "No data for sensor" });
            return Ok(latest);
        }

        // GET /api/sensors/{id}/average?from=...&to=...
        [HttpGet("{id:guid}/average")]
        public IActionResult GetAverage(Guid id, [FromQuery] string? from, [FromQuery] string? to)
        {
            if (string.IsNullOrEmpty(from) || string.IsNullOrEmpty(to))
                return BadRequest(new { message = "'from' and 'to' query parameters are required and must be ISO-8601 UTC." });

            if (!DateTime.TryParse(from, null, System.Globalization.DateTimeStyles.AdjustToUniversal | System.Globalization.DateTimeStyles.AssumeUniversal, out var fromUtc)
             || !DateTime.TryParse(to, null, System.Globalization.DateTimeStyles.AdjustToUniversal | System.Globalization.DateTimeStyles.AssumeUniversal, out var toUtc))
            {
                return BadRequest(new { message = "Invalid date format. Use ISO-8601 UTC (e.g. 2025-09-27T10:00:00Z)." });
            }

            if (fromUtc > toUtc) return BadRequest(new { message = "'from' must be earlier than or equal to 'to'." });

            var avg = _svc.GetAverageTemperature(id, fromUtc, toUtc);
            if (avg == null) return NotFound(new { message = "No samples in provided range." });

            return Ok(new { sensorId = id, from = fromUtc, to = toUtc, averageTemperatureC = avg });
        }
    }

}
