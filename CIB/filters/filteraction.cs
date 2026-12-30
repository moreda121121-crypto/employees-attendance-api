using Microsoft.AspNetCore.Mvc.Filters;

namespace CIB.filters
{
    public class filteraction : IActionFilter
    {
        private readonly ILogger<filteraction> logger;

        public filteraction(ILogger<filteraction> logger)
        {
            this.logger = logger;
        }
        public void OnActionExecuting(ActionExecutingContext context)
        {
            logger.LogInformation($"[OnActionExecuted] Action: {context.ActionDescriptor.DisplayName}, Controller: {context.Controller}");
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            logger.LogInformation($"[OnActionExecuted] Action: {context.ActionDescriptor.DisplayName}, Controller: {context.Controller}");
        }
    }
}
