using PayHub.API.Middleware;

namespace PayHub.API.Extensions;

public static class MiddlewareExtensions
{
    public static IApplicationBuilder UseStandardResponse(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<StandardResponseMiddleware>();
    }
}