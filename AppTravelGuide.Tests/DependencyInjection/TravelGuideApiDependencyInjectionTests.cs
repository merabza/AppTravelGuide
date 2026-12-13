using System.Linq;
using System.Threading.Tasks;
using AppTravelGuide.WebApi.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Moq;
using Serilog;
using Xunit;

namespace AppTravelGuide.Tests.DependencyInjection;

public sealed class TravelGuideApiDependencyInjectionTests
{
    // the endpoint groups of the route list, the visit and the photos come with the next stage of TravelGuide#2
    [Fact]
    public async Task UseTravelGuideApiEndpoints_MapsNoEndpointYet()
    {
        await using WebApplication app = WebApplication.CreateBuilder().Build();

        bool mapped = app.UseTravelGuideApiEndpoints(null);

        Assert.True(mapped);
        Assert.Empty(((IEndpointRouteBuilder)app).DataSources.SelectMany(s => s.Endpoints));
    }

    [Fact]
    public async Task UseTravelGuideApiEndpoints_LogsTheStartAndTheEnd()
    {
        await using WebApplication app = WebApplication.CreateBuilder().Build();
        var logger = new Mock<ILogger>();

        app.UseTravelGuideApiEndpoints(logger.Object);

        logger.Verify(l => l.Information("{MethodName} Started", "UseTravelGuideApiEndpoints"), Times.Once);
        logger.Verify(l => l.Information("{MethodName} Finished", "UseTravelGuideApiEndpoints"), Times.Once);
    }
}
