namespace Kiki.TypedIds.AspNetCore;

using System.Globalization;
using TypedIds;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

public class RouteConstraint : IRouteConstraint
{
    public bool Match(
        HttpContext? httpContext, 
        IRouter? route, 
        string routeKey, 
        RouteValueDictionary values,
        RouteDirection routeDirection)
    {
        if (!values.TryGetValue(routeKey, out var value) ||
            value is null)
        {
            return false;
        }

        var valueString = Convert.ToString(
            value,
            CultureInfo.InvariantCulture);
        
        if (string.IsNullOrWhiteSpace(valueString))
        {
            return false;
        }
        
        return TypeId.TryParse(
            valueString, 
            CultureInfo.InvariantCulture, 
            out _);
    }
}