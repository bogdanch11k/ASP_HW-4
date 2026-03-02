using System.Diagnostics;

namespace HW_4_ASP.Middleware;

public class ProfillingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ProfillingMiddleware> _logger;

    public ProfillingMiddleware(RequestDelegate next, ILogger<ProfillingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var timer = Stopwatch.StartNew();
        await _next(context);
        
        timer.Stop();
        _logger.LogInformation($"Request {context.Request.Path} took {timer.Elapsed}");
    }
}