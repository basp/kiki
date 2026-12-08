namespace Kiki.TypedIds.AspNetCore;

using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

public static class Extensions
{
    public static IServiceCollection AddTypeIdRouting(
        this IServiceCollection services)
    {
        services.Configure<RouteOptions>(options =>
        {
            options.SetParameterPolicy<RouteConstraint>("typeid");
        });
        
        return services;
    }
}