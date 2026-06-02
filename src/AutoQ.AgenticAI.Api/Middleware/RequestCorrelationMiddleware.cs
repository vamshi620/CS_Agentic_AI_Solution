namespace AutoQ.AgenticAI.Api.Middleware;

public class RequestCorrelationMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Headers.TryGetValue("x-correlation-id", out var correlationId))
        {
            correlationId = Guid.NewGuid().ToString();
            context.Request.Headers["x-correlation-id"] = correlationId;
        }

        context.Response.Headers["x-correlation-id"] = correlationId;
        
        await next(context);
    }
}
