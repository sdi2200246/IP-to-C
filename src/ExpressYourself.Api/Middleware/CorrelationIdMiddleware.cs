namespace ExpressYourself.Api.Middleware;

public sealed class CorrelationIdMiddleware(RequestDelegate next, ILogger<CorrelationIdMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = Guid.NewGuid();
        context.Response.Headers["X-Correlation-ID"] = correlationId.ToString();

        using (logger.BeginScope(new Dictionary<string, object> { ["CorrelationId"] = correlationId }))
        {
            // Warning only so it shows on the console for this project.
            logger.LogWarning("API hit: {Method} {Path}{Query}",
                context.Request.Method, context.Request.Path.ToString(), context.Request.QueryString.ToString());

            await next(context);
        }
    }
}
