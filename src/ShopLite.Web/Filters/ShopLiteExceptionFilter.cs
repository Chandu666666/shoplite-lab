using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ShopLite.Web.Filters;

public class ShopLiteExceptionFilter : IExceptionFilter
{
    private readonly ILogger<ShopLiteExceptionFilter> _logger;

    public ShopLiteExceptionFilter(
        ILogger<ShopLiteExceptionFilter> logger)
    {
        _logger = logger;
    }

    public void OnException(ExceptionContext context)
    {
        var traceId = context.HttpContext.TraceIdentifier;
        _logger.LogError(context.Exception,
            "Unhandled exception. TraceId {TraceId}", traceId);

        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Something went wrong"
        };
        problem.Extensions["traceId"] = traceId;

        context.Result = new ObjectResult(problem)
        {
            StatusCode = StatusCodes.Status500InternalServerError,
            ContentTypes = { "application/problem+json" }
        };
        context.ExceptionHandled = true;
    }
}
