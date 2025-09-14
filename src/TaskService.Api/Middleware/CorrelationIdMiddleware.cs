using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace TaskService.Api.Middleware
{
    public class CorrelationIdMiddleware
    {
        private readonly RequestDelegate _next;

        public CorrelationIdMiddleware(RequestDelegate next) => _next = next;

        public async Task Invoke(HttpContext ctx)
        {
            if (!ctx.Request.Headers.TryGetValue("X-Correlation-ID", out var cid))
                cid = Guid.NewGuid().ToString();

            ctx.Response.Headers["X-Correlation-ID"] = cid!;
            await _next(ctx);
        }
    }
}
