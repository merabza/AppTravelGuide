using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using AppTravelGuide.Tests.TestInfrastructure;
using BackendCarcassShared.Contracts.V1.Routes;
using Xunit;

namespace AppTravelGuide.Tests.DependencyInjection;

// The routes Program.cs adds around the API: Carcass' endpoints behind authorization and the API's own 404, so an
// unknown API address never gets the SPA's index.html.
public sealed class HostRoutingTests
{
    [Fact]
    public async Task CarcassUserRights_WithoutAToken_AnswersUnauthorized()
    {
        await using var factory = new TravelGuideHostFactory();
        using HttpClient client = factory.CreateClient();

        using HttpResponseMessage response = await client.GetAsync(CarcassApiRoutes.ApiBase +
                                                                   CarcassApiRoutes.UserRights.UserRightsBase +
                                                                   CarcassApiRoutes.UserRights.IsCurrentUserValid);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UnknownApiAddress_AnswersNotFound()
    {
        await using var factory = new TravelGuideHostFactory();
        using HttpClient client = factory.CreateClient();

        using HttpResponseMessage response = await client.GetAsync("api/v1/no-such-route");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
