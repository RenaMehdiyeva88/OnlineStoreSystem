using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Threading.Tasks;

namespace OnlineStoreSystem.AppUI.Services
{
    public class ExceptionDumpService : IExceptionDumpService
    {
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<ExceptionDumpService> _logger;

        public ExceptionDumpService(IWebHostEnvironment env, ILogger<ExceptionDumpService> logger)
        {
            _env = env;
            _logger = logger;
        }

        public Task<string> SaveAsync(Exception ex, string? tag = null)
        {
            return SaveAsync(ex.ToString(), tag);
        }

        public async Task<string> SaveAsync(string details, string? tag = null)
        {
            var logsDir = Path.Combine(_env.ContentRootPath, "Logs");
            Directory.CreateDirectory(logsDir);

            var fileName = $"exception_{DateTime.UtcNow:yyyyMMdd_HHmmss_fff}_{Guid.NewGuid():N}.log";
            var path = Path.Combine(logsDir, fileName);

            var header = $"Timestamp: {DateTime.UtcNow:O}\nTag: {tag}\nPath: {path}\n\n";
            await File.WriteAllTextAsync(path, header + details);

            _logger.LogInformation("Saved exception dump to {Path}", path);
            return path;
        }
    }
}
