using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using AppTravelGuide.Tests.TestInfrastructure;
using BackendCarcassShared.Contracts.V1.Routes;
using Xunit;

namespace AppTravelGuide.Tests.DependencyInjection;

// The routes Program.cs adds around the API: Carcass' and TravelGuide's endpoints behind authorization and the API's
// own 404, so an unknown API address never gets the SPA's index.html.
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

    [Theory]
    [InlineData("api/v1/startpoints")]
    [InlineData("api/v1/roadtimeintervals")]
    [InlineData("api/v1/recommendedplaces?fromPointId=1")]
    [InlineData("api/v1/motorcycles")]
    [InlineData("api/v1/visits/bylocation/1")]
    [InlineData("api/v1/visits/1/images/1")]
    public async Task TravelGuideGet_WithoutAToken_AnswersUnauthorized(string address)
    {
        await using var factory = new TravelGuideHostFactory();
        using HttpClient client = factory.CreateClient();

        using HttpResponseMessage response = await client.GetAsync(address);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task NewVisit_WithoutAToken_AnswersUnauthorized()
    {
        await using var factory = new TravelGuideHostFactory();
        using HttpClient client = factory.CreateClient();
        using var content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json");

        using HttpResponseMessage response = await client.PostAsync("api/v1/visits", content);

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
