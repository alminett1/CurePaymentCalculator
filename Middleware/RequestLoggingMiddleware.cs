using System.Diagnostics;

namespace CurePaymentCalculator.Middleware
{
    //Writes one line to logs/app.log for every request
    public class RequestLoggingMiddleware
    {
        //Class Variables
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;
        private readonly string _logFile;

        private static readonly object _fileLock = new();

        //Constructor
        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger, IWebHostEnvironment env)
        {
            _next = next;
            _logger = logger;

            var logDir = Path.Combine(env.ContentRootPath, "logs");
            Directory.CreateDirectory(logDir);
            _logFile = Path.Combine(logDir, "app.log");
        }

        //Async Task to handle requests
        public async Task InvokeAsync(HttpContext context)
        {
            var sw = Stopwatch.StartNew();
            var crashed = false;
            try
            {
                await _next(context);
            }
            catch
            {
                crashed = true;
                throw;
            }
            finally
            {
                sw.Stop();

                //Build the log line
                var utc = DateTime.UtcNow.ToString("o");
                var method = context.Request.Method;
                var path = context.Request.Path.ToString();
                var status = crashed ? 500 : context.Response.StatusCode;
                var line = $"{utc} {method} {path} {status} {sw.ElapsedMilliseconds}ms";

                //Log to console
                _logger.LogInformation("{Line}", line);

                //Try to log to the file
                try
                {
                    lock (_fileLock)
                    {
                        File.AppendAllText(_logFile, line + Environment.NewLine);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to write to the log file.");
                }
            }
        }
    }
}
