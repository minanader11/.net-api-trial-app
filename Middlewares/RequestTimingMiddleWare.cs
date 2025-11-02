using System.Diagnostics;

namespace ApiApp.Middlewares
{
    public class RequestTimingMiddleWare
    {
        private readonly RequestDelegate _requestDelegate;
        private readonly ILogger<RequestTimingMiddleWare> _logger;

        public RequestTimingMiddleWare(RequestDelegate request,ILogger<RequestTimingMiddleWare> logger)
        {
            _requestDelegate = request;
            _logger = logger;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            // Start measuring time
            var stopwatch = Stopwatch.StartNew();

            // Call the next middleware in the pipeline
            await _requestDelegate(context);

            // Stop measuring time
            stopwatch.Stop();

            // Log the request path and how long it took
           _logger.LogInformation($"Request to {context.Request.Path} took {stopwatch.ElapsedMilliseconds} ms");
        }
    }
}
