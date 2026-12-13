using System.Security.Claims;
using Krznaric_AADBDT.Data;
using Krznaric_AADBDT.Models;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Krznaric_AADBDT.Aspects
{
    public class LogActionAttribute : ActionFilterAttribute
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            await next();

            var message = context.HttpContext.Items["LogMessage"] as string;
            if (message == null)
            {
                return;
            }

            var dbContext = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
            dbContext.ActionLogs.Add(new ActionLog
            {
                UserId = context.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                CreatedAt = DateTime.Now,
                Operation = message
            });
            dbContext.SaveChanges();
        }
    }
}