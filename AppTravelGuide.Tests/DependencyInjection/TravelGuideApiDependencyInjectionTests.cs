using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AppTravelGuide.Application;
using AppTravelGuide.WebApi.DependencyInjection;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Routing;
using Moq;
using Serilog;
using SystemTools.Application.Abstractions;
using Xunit;

namespace AppTravelGuide.Tests.DependencyInjection;

public sealed class TravelGuideApiDependencyInjectionTests
{
    [Fact]
    public async Task UseTravelGuideApiEndpoints_MapsTheRouteListRoutes_ThatRequireAuthorization()
    {
        await using WebApplication app = BuildApp();

        bool mapped = app.UseTravelGuideApiEndpoints(null);

        Assert.True(mapped);
        AssertRoutes(app, ("GET", "api/v1/startpoints"), ("GET", "api/v1/roadtimeintervals"),
            ("GET", "api/v1/recommendedplaces"));
    }

    [Fact]
    public async Task UseTravelGuideApiEndpoints_MapsTheVisitRoutes_ThatRequireAuthorization()
    {
        await using WebApplication app = BuildApp();

        app.UseTravelGuideApiEndpoints(null);

        AssertRoutes(app, ("GET", "api/v1/motorcycles"), ("GET", "api/v1/visits/bylocation/{locationId:int}"),
            ("POST", "api/v1/visits"), ("POST", "api/v1/visits/{visitId:int}/images"),
            ("GET", "api/v1/visits/{visitId:int}/images/{visitImageId:int}"));
    }

    // the upload is a form post behind a Bearer token: an antiforgery check would refuse it, and Local mode has no
    // antiforgery services at all
    [Fact]
    public async Task UseTravelGuideApiEndpoints_TheImageUpload_SkipsTheAntiforgeryCheck()
    {
        await using WebApplication app = BuildApp();

        app.UseTravelGuideApiEndpoints(null);

        RouteEndpoint upload = Endpoints(app).Single(e =>
            e.RoutePattern.RawText!.Trim('/') == "api/v1/visits/{visitId:int}/images" &&
            e.Metadata.GetMetadata<IHttpMethodMetadata>()!.HttpMethods.Single() == "POST");
        Assert.False(upload.Metadata.GetMetadata<IAntiforgeryMetadata>()?.RequiresValidation ?? false);
    }

    [Fact]
    public async Task UseTravelGuideApiEndpoints_LogsTheStartAndTheEnd()
    {
        await using WebApplication app = BuildApp();
        var logger = new Mock<ILogger>();

        app.UseTravelGuideApiEndpoints(logger.Object);

        logger.Verify(l => l.Information("{MethodName} Started", "UseTravelGuideApiEndpoints"), Times.Once);
        logger.Verify(l => l.Information("{MethodName} Finished", "UseTravelGuideApiEndpoints"), Times.Once);
        // the endpoint groups log to the same logger
        logger.Verify(l => l.Information("{MethodName} Started", "UseRouteEndpoints"), Times.Once);
        logger.Verify(l => l.Information("{MethodName} Started", "UseVisitEndpoints"), Times.Once);
    }

    private static void AssertRoutes(WebApplication app, params (string Method, string Path)[] expected)
    {
        List<RouteEndpoint> endpoints =
        [
            .. Endpoints(app).Where(e => expected.Any(x => x.Path == e.RoutePattern.RawText!.Trim('/')))
        ];
        Assert.Equal(expected.OrderBy(e => e.Path, StringComparer.Ordinal).ThenBy(e => e.Method, StringComparer.Ordinal),
            endpoints.Select(e => (Method: e.Metadata.GetMetadata<IHttpMethodMetadata>()!.HttpMethods.Single(),
                    Path: e.RoutePattern.RawText!.Trim('/'))).OrderBy(e => e.Path, StringComparer.Ordinal)
                .ThenBy(e => e.Method, StringComparer.Ordinal));
        Assert.All(endpoints, e => Assert.NotNull(e.Metadata.GetMetadata<IAuthorizeData>()));
    }

    private static IEnumerable<RouteEndpoint> Endpoints(WebApplication app)
    {
        return ((IEndpointRouteBuilder)app).DataSources.SelectMany(s => s.Endpoints).OfType<RouteEndpoint>();
    }

    private static WebApplication BuildApp()
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder();
        builder.Services.AddApplication(null, typeof(AssemblyReference));
        return builder.Build();
    }
}
