using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace ApiApp.Filters
{
    public class ExecutionTimeFilter : IAsyncActionFilter
    {
        private Stopwatch _stopwatch;
        private readonly ILogger<ExecutionTimeFilter> _logger;
        public ExecutionTimeFilter(ILogger<ExecutionTimeFilter> logger)
        {
            _logger = logger;
        }
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // 🎯 Get controller and action names
            var controllerName = context.RouteData.Values["controller"];
            var actionName = context.RouteData.Values["action"];

            // 🧩 Log parameters
            var parameters = context.ActionArguments.Select(kv => $"{kv.Key}: {kv.Value}");
            var parameterString = string.Join(", ", parameters);

            _logger.LogInformation("➡️ Starting action {Controller}.{Action} with parameters: {Parameters}",
                controllerName, actionName, parameterString);

            // 🕒 Start timer
            var stopwatch = Stopwatch.StartNew();

            // ⏭ Execute the action
            var resultContext = await next();

            // ⏹ Stop timer
            stopwatch.Stop();

            // 🧾 Log after execution
            _logger.LogInformation("✅ Finished action {Controller}.{Action} in {Elapsed} ms",
                controllerName, actionName, stopwatch.ElapsedMilliseconds);
        }
    }
}
