using Microsoft.AspNetCore.Mvc.Filters;
using ShiftSync.Data;
using ShiftSync.Models; 

namespace ShiftSync.Filters 
{ 
    public class AuditLogAttributes : ActionFilterAttribute 
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next) 
        { 
            var resultContext = await next();
            var DbContext = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>(); // Get the database context from the service provider
            var log = new AuditLog {
                Action = context.HttpContext.Request.Method, 
                Route = context.HttpContext.Request.Path,
                
            };
            DbContext.AuditLogs.Add(log); // Add the log entry to the database
            await DbContext.SaveChangesAsync(); // Save changes to the database
        }
    }
} 