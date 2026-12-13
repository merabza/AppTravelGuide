using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using TravelGuideDbPart.Db.DependencyInjection;

namespace AppTravelGuide.Tests.TestInfrastructure;

// Program.cs on a TestServer. The environment is not Development, so the user secrets stay unread, and the database
// is unreachable: a request that reached the database would fail instead of touching a real one.
internal sealed class TravelGuideHostFactory : WebApplicationFactory<Program>
{
    // Program.cs reads the configuration while it registers the services, so these go in as host settings
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting(TravelGuideDatabaseDependencyInjection.ConnectionStringConfigurationKey,
            "Server=tcp:127.0.0.1,1;Database=AppTravelGuideTests;Integrated Security=True;Connect Timeout=1");
    }
}
