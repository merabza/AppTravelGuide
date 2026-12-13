using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using AppTravelGuide.Tests.TestInfrastructure;
using BackendCarcassShared.Contracts.Errors;
using BackendCarcassShared.Contracts.V1.Requests;
using BackendCarcassShared.Contracts.V1.Routes;
using Xunit;

namespace AppTravelGuide.Tests.DependencyInjection;

// The host must register the FluentValidation validators of BackendCarcass.Api, or the ValidationDecorator finds none
// and lets the authentication commands through unchecked (AppErrataGe#20 found this in errata).
public sealed class HostValidationTests
{
    private const string RegistrationRoute = CarcassApiRoutes.ApiBase +
                                             CarcassApiRoutes.Authentication.AuthenticationBase +
                                             CarcassApiRoutes.Authentication.Registration;

    [Fact]
    public async Task Registration_WithADifferentConfirmation_IsRejectedByTheCarcassValidator()
    {
        await using var factory = new TravelGuideHostFactory();
        using HttpClient client = factory.CreateClient();

        using HttpResponseMessage response = await client.PostAsJsonAsync(RegistrationRoute,
            new RegistrationRequest
            {
                Email = "tester@example.com",
                FirstName = "ტესტერი",
                LastName = "ტესტერაძე",
                UserName = "tester",
                Password = "TravelGuide-2026-first",
                ConfirmPassword = "TravelGuide-2026-second"
            });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using JsonDocument problem = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        JsonElement error = Assert.Single(problem.RootElement.GetProperty("errors").EnumerateArray());
        Assert.Equal(AuthenticationApiErrors.PasswordsDoNotMatchErrCode, error.GetProperty("code").GetString());
        Assert.Equal(AuthenticationApiErrors.PasswordsDoNotMatchErrMessage,
            error.GetProperty("description").GetString());
    }
}
