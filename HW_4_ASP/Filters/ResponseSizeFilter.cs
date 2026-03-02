using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HW_4_ASP.Filters;

public class ResponseSizeFilter : Attribute, IResultFilter
{
    public void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is ObjectResult objectResult)
        {
            var content = System.Text.Json.JsonSerializer.Serialize(objectResult.Value);
            
            if (content.Length > 200)
            {
                context.Result = new BadRequestObjectResult("Response is too large (more than 200 characters).");
            }
        }
    }

    public void OnResultExecuted(ResultExecutedContext context) { }
}