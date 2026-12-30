using System;
using Azure;

namespace CIB.medill_ware
{
    public class retelimetmiddelwere
    {
        private readonly RequestDelegate next;
        private static int count = 0;
        private static DateTime Date = DateTime.Now;
        public retelimetmiddelwere(RequestDelegate next )
        {
            this.next = next;
        }
        public async Task invoke(HttpContext context)
        {
            count++;
            if (DateTime.Now.Subtract(Date).Seconds > 5)
            {
                count = 1;
                Date = DateTime.Now;
                await next(context);
            }
            else
            {
                if (count > 5)
                {
                    Date = DateTime.Now;
                    await context.Response.WriteAsync("rete limit");
                }
                else
                {
                    Date = DateTime.Now;
                    await next(context);
                }
            }

        }
    }
}

