using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;
using Krznaric_AADBDT.Metrics;

namespace Krznaric_AADBDT.Aspects
{
    public class MeasureTimeAttribute : ActionFilterAttribute
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var stopwatch = Stopwatch.StartNew();

            await next();

            stopwatch.Stop();
            Console.WriteLine($"{context.ActionDescriptor.DisplayName} took {stopwatch.ElapsedMilliseconds} ms");

            AppMetrics.ActionDuration.Record(stopwatch.ElapsedMilliseconds,
                new KeyValuePair<string, object?>("action", context.ActionDescriptor.RouteValues["action"]));
        }
    }
}