namespace HW_4_ASP.Middleware;

public class CopyrightMiddleware
{
    private readonly RequestDelegate _next;
    
    public CopyrightMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        var originalBodyStream = context.Response.Body;
        
        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;
        
        await _next(context);
        
        context.Response.Body = originalBodyStream;
        responseBody.Seek(0, SeekOrigin.Begin);
        
        var content = await new StreamReader(responseBody).ReadToEndAsync();
        var signedContent = content + $"\n Copyright by Bohdan Olijnyk";
        
        await context.Response.WriteAsync(signedContent);
    }
}