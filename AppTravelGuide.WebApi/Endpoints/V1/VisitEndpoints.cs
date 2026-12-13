using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using AppTravelGuide.Application.Visits.AddVisitImage;
using AppTravelGuide.Application.Visits.CreateVisit;
using AppTravelGuide.Application.Visits.GetLocationVisits;
using AppTravelGuide.Application.Visits.GetMotorcycles;
using AppTravelGuide.Application.Visits.GetVisitImage;
using AppTravelGuide.WebApi.Filters;
using AppTravelGuideShared.Contracts.Models;
using AppTravelGuideShared.Contracts.V1.Routes;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Serilog;
using SystemTools.Application.Abstractions.Messaging;
using SystemTools.SharedKernel;
using TravelGuideCore.Domain.MotorcycleModels;
using TravelGuideCore.Domain.VisitImages;
using TravelGuideCore.Domain.VisitModels;
using WebSystemTools.WebApi.Abstractions.Infrastructure;

namespace AppTravelGuide.WebApi.Endpoints.V1;

//ვიზიტის დაფიქსირება: მოტოციკლები, ლოკაციის ვიზიტები, ახალი ვიზიტი და მისი სურათები. GET-ს ნახვის, POST-ს შექმნის
//უფლება სჭირდება თავისი ცხრილისა (Motorcycles, Visits, VisitImages)
// ReSharper disable once UnusedType.Global
public static class VisitEndpoints
{
    public static bool UseVisitEndpoints(this IEndpointRouteBuilder endpoints, ILogger? debugLogger)
    {
        debugLogger?.Information("{MethodName} Started", nameof(UseVisitEndpoints));

        RouteGroupBuilder motorcycles = endpoints
            .MapGroup(ApiRoutes.ApiBase + ApiRoutes.MotorcyclesRoute.MotorcyclesBase).RequireAuthorization()
            .AddEndpointFilter(new TableRightsFilter<MotorcycleModel>());
        motorcycles.MapGet(ApiRoutes.MotorcyclesRoute.GetMotorcycles, GetMotorcycles);

        RouteGroupBuilder visits = endpoints.MapGroup(ApiRoutes.ApiBase + ApiRoutes.VisitsRoute.VisitsBase)
            .RequireAuthorization().AddEndpointFilter(new TableRightsFilter<VisitModel>());
        visits.MapGet(ApiRoutes.VisitsRoute.GetLocationVisits, GetLocationVisits);
        visits.MapPost(ApiRoutes.VisitsRoute.PostVisit, CreateVisit);

        //ფაილის ატვირთვა ფორმითაა (multipart/form-data). Bearer ტოკენით დაცულ API-ს cookie არ აქვს, ამიტომ
        //antiforgery-ის შემოწმება აქ არაფერს იცავს და Local რეჟიმში მისი სერვისიც არ არის რეგისტრირებული
        RouteGroupBuilder visitImages = endpoints
            .MapGroup(ApiRoutes.ApiBase + ApiRoutes.VisitImagesRoute.VisitImagesBase).RequireAuthorization()
            .AddEndpointFilter(new TableRightsFilter<VisitImage>());
        visitImages.MapPost(ApiRoutes.VisitImagesRoute.PostVisitImage, AddVisitImage).DisableAntiforgery();
        visitImages.MapGet(ApiRoutes.VisitImagesRoute.GetVisitImage, GetVisitImage);

        debugLogger?.Information("{MethodName} Finished", nameof(UseVisitEndpoints));

        return true;
    }

    // GET api/v1/motorcycles
    public static async Task<Results<Ok<List<MotorcycleListItemModel>>, ProblemHttpResult>> GetMotorcycles(
        IQueryHandler<MotorcyclesRequestQuery, List<MotorcycleListItemModel>> handler,
        CancellationToken cancellationToken = default)
    {
        Debug.WriteLine($"Call {nameof(MotorcyclesQueryHandler)} from {nameof(GetMotorcycles)}");
        Result<List<MotorcycleListItemModel>> result =
            await handler.Handle(new MotorcyclesRequestQuery(), cancellationToken);
        return result
            .Match<List<MotorcycleListItemModel>, Results<Ok<List<MotorcycleListItemModel>>, ProblemHttpResult>>(
                success => TypedResults.Ok(success), errors => (ProblemHttpResult)CustomResults.Problem(errors));
    }

    // GET api/v1/visits/bylocation/{locationId:int}
    //   200 OK ვიზიტებით (უვიზიტო ლოკაციისას ცარიელი სია); 404 — ლოკაცია არ არის
    public static async Task<Results<Ok<List<LocationVisitModel>>, ProblemHttpResult>> GetLocationVisits(
        [FromRoute] int locationId, IQueryHandler<LocationVisitsRequestQuery, List<LocationVisitModel>> handler,
        CancellationToken cancellationToken = default)
    {
        Debug.WriteLine($"Call {nameof(LocationVisitsQueryHandler)} from {nameof(GetLocationVisits)}");
        Result<List<LocationVisitModel>> result =
            await handler.Handle(new LocationVisitsRequestQuery { LocationId = locationId }, cancellationToken);
        return result.Match<List<LocationVisitModel>, Results<Ok<List<LocationVisitModel>>, ProblemHttpResult>>(
            success => TypedResults.Ok(success), errors => (ProblemHttpResult)CustomResults.Problem(errors));
    }

    // POST api/v1/visits
    //   200 OK ახალი ვიზიტის იდენტიფიკატორით; 404 — ლოკაცია ან მოტოციკლი არ არის; 400 — ვალიდაციის შეცდომა
    public static async Task<Results<Ok<int>, ProblemHttpResult>> CreateVisit([FromBody] CreateVisitRequestModel data,
        ICommandHandler<CreateVisitRequestCommand, int> handler, CancellationToken cancellationToken = default)
    {
        Debug.WriteLine($"Call {nameof(CreateVisitCommandHandler)} from {nameof(CreateVisit)}");
        Result<int> result = await handler.Handle(new CreateVisitRequestCommand { Data = data }, cancellationToken);
        return result.Match<int, Results<Ok<int>, ProblemHttpResult>>(success => TypedResults.Ok(success),
            errors => (ProblemHttpResult)CustomResults.Problem(errors));
    }

    // POST api/v1/visits/{visitId:int}/images — multipart/form-data, ფაილის ველი file
    //   200 OK სურათის ჩანაწერით; 404 — ვიზიტი არ არის; 400 — ფაილი არ არის, დიდია ან JPEG/PNG/WebP არ არის
    public static async Task<Results<Ok<VisitImageModel>, ProblemHttpResult>> AddVisitImage([FromRoute] int visitId,
        IFormFile? file, ICommandHandler<AddVisitImageRequestCommand, VisitImageModel> handler,
        CancellationToken cancellationToken = default)
    {
        Debug.WriteLine($"Call {nameof(AddVisitImageCommandHandler)} from {nameof(AddVisitImage)}");

        //შიგთავსი მხოლოდ დასაშვები ზომისას იკითხება; ზომას (ცარიელსაც და დიდსაც) ვალიდატორი ამოწმებს
        long length = file?.Length ?? 0;
        ReadOnlyMemory<byte> content = ReadOnlyMemory<byte>.Empty;
        if (file is not null && length is > 0 and <= AddVisitImageCommandValidator.MaxBytes)
        {
            await using Stream stream = file.OpenReadStream();
            using var memoryStream = new MemoryStream((int)length);
            await stream.CopyToAsync(memoryStream, cancellationToken);
            content = memoryStream.ToArray();
        }

        Result<VisitImageModel> result = await handler.Handle(
            new AddVisitImageRequestCommand { VisitId = visitId, Length = length, Content = content },
            cancellationToken);
        return result.Match<VisitImageModel, Results<Ok<VisitImageModel>, ProblemHttpResult>>(
            success => TypedResults.Ok(success), errors => (ProblemHttpResult)CustomResults.Problem(errors));
    }

    // GET api/v1/visits/{visitId:int}/images/{visitImageId:int}
    //   200 სურათის ფაილით; 404 — ვიზიტს ასეთი სურათი არ აქვს ან ფაილი საქაღალდეში არ არის
    public static async Task<Results<FileStreamHttpResult, ProblemHttpResult>> GetVisitImage([FromRoute] int visitId,
        [FromRoute] int visitImageId, IQueryHandler<VisitImageRequestQuery, VisitImageFileModel> handler,
        CancellationToken cancellationToken = default)
    {
        Debug.WriteLine($"Call {nameof(VisitImageQueryHandler)} from {nameof(GetVisitImage)}");
        Result<VisitImageFileModel> result = await handler.Handle(
            new VisitImageRequestQuery { VisitId = visitId, VisitImageId = visitImageId }, cancellationToken);
        return result.Match<VisitImageFileModel, Results<FileStreamHttpResult, ProblemHttpResult>>(
            success => TypedResults.Stream(success.Content, success.ContentType),
            errors => (ProblemHttpResult)CustomResults.Problem(errors));
    }
}
