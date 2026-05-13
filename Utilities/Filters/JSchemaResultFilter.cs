using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Utilities.Responses;

namespace Utilities.Filters;

public class JSchemaResultFilter : IAsyncResultFilter
{
    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        if (context.Result is ObjectResult objectResult)
        {
            var statusCode = objectResult.StatusCode ?? 200;
            
            // MS 2: Student & Academic Management
            string prefix = "ST_";
            
            var wrapper = new ApiResponse<object>(
                statusCode,
                $"{prefix}{statusCode}",
                objectResult.Value
            );

            objectResult.Value = wrapper;
        }
        else if (context.Result is StatusCodeResult statusCodeResult)
        {
            var statusCode = statusCodeResult.StatusCode;
            context.Result = new ObjectResult(new ApiResponse<object>(
                statusCode,
                $"ST_{statusCode}",
                null
            )) { StatusCode = statusCode };
        }

        await next();
    }
}
