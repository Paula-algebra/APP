using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;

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
        }
    }
}