using Microsoft.AspNetCore.Routing;
using Serilog;

namespace AppTravelGuide.WebApi.DependencyInjection;

// ReSharper disable once UnusedType.Global
public static class TravelGuideApiDependencyInjection
{
    //TravelGuide-ის endpoint-ების ჯგუფები (მარშრუტების სია, ვიზიტი, სურათები) მე-3 ეტაპზე ემატება (TravelGuide#2)
    public static bool UseTravelGuideApiEndpoints(this IEndpointRouteBuilder endpoints, ILogger? debugLogger)
    {
        debugLogger?.Information("{MethodName} Started", nameof(UseTravelGuideApiEndpoints));

        debugLogger?.Information("{MethodName} Finished", nameof(UseTravelGuideApiEndpoints));

        return true;
    }
}
