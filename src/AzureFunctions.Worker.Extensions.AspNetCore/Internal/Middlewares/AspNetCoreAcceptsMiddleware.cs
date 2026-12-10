using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Formatters;

namespace AzureFunctions.Worker.Extensions.AspNetCore.Internal.Middlewares;

/// <summary>
/// Answers 415 for a request body the function does not accept, the check routing makes for MVC actions.
/// </summary>
internal static class AspNetCoreAcceptsMiddleware
{
    public static Task InvokeAsync(HttpContext httpContext, RequestDelegate next)
    {
        var accepts = httpContext.GetEndpoint()?.Metadata.GetMetadata<FunctionAcceptsMetadata>()?.Accepts;

        if (accepts is null || accepts.ContentTypes.Count == 0 || IsAccepted(httpContext.Request.ContentType, accepts.ContentTypes, accepts.IsOptional))
        {
            return next(httpContext);
        }

        httpContext.Response.StatusCode = StatusCodes.Status415UnsupportedMediaType;

        return Task.CompletedTask;
    }

    private static bool IsAccepted(string? contentType, IReadOnlyList<string> acceptedTypes, bool isOptional)
    {
        if (string.IsNullOrEmpty(contentType))
        {
            return isOptional;
        }

        var requestType = new MediaType(contentType);

        return acceptedTypes.Any(acceptedType => requestType.IsSubsetOf(new MediaType(acceptedType)));
    }
}
