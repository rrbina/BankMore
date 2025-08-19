using System.Diagnostics.CodeAnalysis;

namespace API.Middlewares;

[ExcludeFromCodeCoverage]
public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UsebankmoreExceptionHandling(this IApplicationBuilder app)
    {
        return app.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}