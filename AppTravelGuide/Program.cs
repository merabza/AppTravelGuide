using System;
using System.Reflection;
using AppTravelGuide.Infrastructure.DependencyInjection;
using AppTravelGuide.WebApi.DependencyInjection;
using AppTravelGuideShared.Contracts.V1.Routes;
using BackendCarcass.Api.DependencyInjection;
using BackendCarcass.Application;
using BackendCarcass.Application.DependencyInjection;
using BackendCarcass.Application.Identity.DependencyInjection;
using BackendCarcass.Application.Repositories.DependencyInjection;
using Figgle.Fonts;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Serilog;
using SystemTools.Application.Abstractions;
using TravelGuideDbPart.Db.DependencyInjection;
using WebSystemTools.ApiExceptionHandler.DependencyInjection;
using WebSystemTools.CorsTools.DependencyInjection;
using WebSystemTools.SerilogLogger;
using WebSystemTools.StaticFilesTools.DependencyInjection;
using WebSystemTools.SwaggerTools.DependencyInjection;
using WebSystemTools.TestToolsApi.DependencyInjection;
using WebSystemTools.ValidationTools.DependencyInjection;
using WebSystemTools.WindowsServiceTools;

try
{
    Console.WriteLine("Loading...");

    const string appName = "App.TravelGuide";
    const string myAllowSpecificOrigins = "_myAllowSpecificOrigins";
    const int versionCount = 1;

    string header = $"{appName} {Assembly.GetEntryAssembly()?.GetName().Version}";
    Console.WriteLine(FiggleFonts.Standard.Render(header));

    WebApplicationBuilder builder = WebApplication.CreateBuilder(new WebApplicationOptions
    {
        ContentRootPath = AppContext.BaseDirectory, Args = args
    });

    bool debugMode = builder.Environment.IsDevelopment();

    ILogger debugLogger = builder.Host.UseSerilogLogger(debugMode, builder.Configuration);
    builder.Host.UseWindowsServiceOnWindows(debugLogger, args);

    // @formatter:off
    builder.Services
        //WebSystemTools
        .AddSwagger(debugLogger, true, versionCount, appName)
        .AddApplication(debugLogger, typeof(AssemblyReference), typeof(AppTravelGuide.Application.AssemblyReference))
        .AddCorsService(myAllowSpecificOrigins, debugLogger, builder.Configuration)
        .AddFluentValidation(debugLogger, AppTravelGuide.Application.AssemblyReference.Assembly,
            BackendCarcass.Api.AssemblyReference.Assembly)
        //BackendCarcass
        .AddCarcassRepositories(debugLogger)
        .AddCarcassIdentity(debugLogger, builder.Configuration)
        .AddScopedAllCarcassApplicationServices(debugLogger)
        //AppTravelGuide
        .AddAppTravelGuideRepositories(debugLogger)
        .AddVisitImageStorage(debugLogger, builder.Configuration)
        .AddTravelGuideDatabase(debugLogger, builder.Configuration);
    // @formatter:on

    //ReSharper disable once using
    await using WebApplication app = builder.Build();

    //WebSystemTools
    // ReSharper disable once RedundantArgumentDefaultValue
    app.UseSwaggerServices(debugLogger, versionCount);
    app.UseApiExceptionHandler(debugLogger);
    app.UseDefaultAndStaticFiles(debugLogger);
    app.UseCorsService(myAllowSpecificOrigins, debugLogger);
    app.UseAuthenticationAndAuthorization(debugLogger);

    app.UseTestToolsApiEndpoints(debugLogger);
    //BackendCarcass
    app.UseBackendCarcassApiEndpoints(myAllowSpecificOrigins, debugLogger);
    //AppTravelGuide
    app.UseTravelGuideApiEndpoints(debugLogger);

    //SPA-ს კლიენტის მხარეს რაუტინგი: უცნობი მისამართისთვის index.html გაიცემა,
    //რომ ბრაუზერში გვერდის განახლებამ ან პირდაპირმა ბმულმა 404 არ დააბრუნოს
    app.MapFallbackToFile("index.html");

    //API-ს უცნობი მისამართები SPA-ს არ უნდა დაუბრუნდეს, ისინი ისევ 404 რჩება
    app.Map("/" + ApiRoutes.ApiBase + "/{*rest}", () => Results.NotFound());

    await app.RunAsync();
    return 0;
}
catch (Exception e)
{
    Log.Fatal(e, "Host terminated unexpectedly");
    return 1;
}
finally
{
    await Log.CloseAndFlushAsync();
}
