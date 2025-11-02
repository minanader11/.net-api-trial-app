using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace ApiApp.Filters
{
    //[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class ExecutionTimeAttribute : ActionFilterAttribute
    {
        private Stopwatch _stopwatch;
        private readonly ILogger<ExecutionTimeAttribute> _logger;
        public ExecutionTimeAttribute(ILogger<ExecutionTimeAttribute> logger)
        {
            _logger = logger;

        }
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            _stopwatch = Stopwatch.StartNew();

            var controllerName = context.RouteData.Values["controller"];
            var actionName = context.RouteData.Values["action"];
            var parameters = string.Join(", ",
                context.ActionArguments.Select(kv => $"{kv.Key}: {kv.Value ?? "null"}"));

            _logger.LogInformation($"➡️ Starting {controllerName}.{actionName} with parameters: {parameters}");
        }

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            _stopwatch.Stop();

            var controllerName = context.RouteData.Values["controller"];
            var actionName = context.RouteData.Values["action"];

            _logger.LogInformation($"✅ Finished {controllerName}.{actionName} in {_stopwatch.ElapsedMilliseconds} ms");
        }
    }
}
