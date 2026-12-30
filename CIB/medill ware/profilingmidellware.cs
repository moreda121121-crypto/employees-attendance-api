using System.Diagnostics;

namespace CIB.medill_ware
{
    public class profilingmidellware
    {
        private readonly RequestDelegate next;
        private readonly ILogger<profilingmidellware> logger;

        public profilingmidellware(RequestDelegate next, ILogger<profilingmidellware> logger)
        {
            this.next = next;
            this.logger = logger;
        }
        public async Task Invoke(HttpContext context )

        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await next(context);
            stopwatch.Stop();
            logger.LogInformation($"requst {context.Request.Path}  took {stopwatch.ElapsedMilliseconds}");

           


        }
    }
}
