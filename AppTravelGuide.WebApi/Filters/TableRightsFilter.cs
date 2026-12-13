using System;
using System.Threading.Tasks;
using BackendCarcass.Application.Identity;
using BackendCarcass.Application.Rights;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SystemTools.SharedKernel;
using SystemTools.SystemToolsShared;

namespace AppTravelGuide.WebApi.Filters;

//TravelGuide-ის endpoint-ები ისევე იცავენ თავს, როგორც Carcass-ის მასტერდატა (errata-ს TableRightsFilter-ის ასლი):
//GET-ს TEntity-ის ცხრილის ნახვის უფლება სჭირდება, POST/PUT/DELETE-ს კი იმავე ცხრილის შესაბამისი CRUD უფლება
//(RightsDeterminer.CheckTableRights). ცხრილი DataTypes-ში უნდა იყოს (200_carcass_menu_roles_rights.sql).
//viewOnly იმ მარშრუტებისთვისაა, რომლებიც მხოლოდ კითხულობენ, მაგრამ POST-ით ან DELETE-ით არიან აღწერილი
public sealed class TableRightsFilter<TEntity> : IEndpointFilter where TEntity : class
{
    private readonly bool _viewOnly;

    // ReSharper disable once ConvertToPrimaryConstructor
    public TableRightsFilter(bool viewOnly = false)
    {
        _viewOnly = viewOnly;
    }

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        IServiceProvider services = context.HttpContext.RequestServices;
        var databaseAbstraction = services.GetRequiredService<IDatabaseAbstraction>();
        var currentUser = services.GetRequiredService<ICurrentUser>();

        var rightsDeterminer = new RightsDeterminer(services.GetRequiredService<IUserRightsRepository>(),
            services.GetRequiredService<ILogger<TableRightsFilter<TEntity>>>(), currentUser, databaseAbstraction);

        string method = _viewOnly ? HttpMethods.Get : context.HttpContext.Request.Method;

        Result checkTableRightsResult = await rightsDeterminer.CheckTableRights(currentUser.Name, method,
            new TableKeyName { TableName = databaseAbstraction.GetTableName<TEntity>() },
            context.HttpContext.RequestAborted);

        if (checkTableRightsResult.IsFailure)
        {
            return Results.BadRequest(checkTableRightsResult.Error);
        }

        return await next(context);
    }
}
