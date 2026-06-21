using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Hosting;
using System;
using System.IO;
using System.Threading.Tasks;

namespace OnlineStoreSystem.AppUI.Controllers
{
    [ApiController]
    [Route("diagnostics")]
    public class DiagnosticsController : ControllerBase
    {
        private readonly Services.IExceptionDumpService _dumper;
        private readonly ILogger<DiagnosticsController> _logger;

        public DiagnosticsController(Services.IExceptionDumpService dumper, ILogger<DiagnosticsController> logger)
        {
            _dumper = dumper;
            _logger = logger;
        }

        public class ExceptionDumpDto
        {
            public string Details { get; set; } = string.Empty;
            public string? Tag { get; set; }
        }

        // POST /diagnostics/log-exception
        // Body (JSON): { "details": "full exception text including inner exceptions", "tag": "optional-tag" }
        [HttpPost("log-exception")]
        public async Task<IActionResult> LogException([FromBody] ExceptionDumpDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Details))
                return BadRequest("No details provided.");

            try
            {
                var path = await _dumper.SaveAsync(dto.Details, dto.Tag);
                return Ok(new { path });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to write exception dump to disk");
                return StatusCode(500, "Failed to write exception dump.");
            }
        }
    }
}
