using AppTravelGuide.WebApi.Endpoints.V1;
using Microsoft.AspNetCore.Routing;
using Serilog;

namespace AppTravelGuide.WebApi.DependencyInjection;

// ReSharper disable once UnusedType.Global
public static class TravelGuideApiDependencyInjection
{
    //TravelGuide-ის endpoint-ების ჯგუფები: მარშრუტების სია და ვიზიტის დაფიქსირება სურათებით (TravelGuide#2)
    public static bool UseTravelGuideApiEndpoints(this IEndpointRouteBuilder endpoints, ILogger? debugLogger)
    {
        debugLogger?.Information("{MethodName} Started", nameof(UseTravelGuideApiEndpoints));

        endpoints.UseRouteEndpoints(debugLogger);
        endpoints.UseVisitEndpoints(debugLogger);

        debugLogger?.Information("{MethodName} Finished", nameof(UseTravelGuideApiEndpoints));

        return true;
    }
}
