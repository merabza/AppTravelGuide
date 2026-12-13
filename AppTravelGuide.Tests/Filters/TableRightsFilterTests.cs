using System.Threading;
using System.Threading.Tasks;
using AppTravelGuide.WebApi.Filters;
using BackendCarcass.Application.Identity;
using BackendCarcass.Application.Rights;
using BackendCarcass.Domain.CrudRightTypes;
using BackendCarcass.Domain.DataTypes;
using BackendCarcass.Domain.MenuItems;
using BackendCarcass.Domain.Roles;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SystemTools.SharedKernel;
using SystemTools.SystemToolsShared;
using TravelGuideCore.Domain.VisitModels;
using Xunit;

namespace AppTravelGuide.Tests.Filters;

// The TravelGuide endpoints are protected by the rights of their own table, the same way Carcass protects
// /masterdata (errata's filter): a GET needs the view right on the table, everything else the matching CRUD right;
// viewOnly is for the routes that only read although they are POST or DELETE.
public sealed class TableRightsFilterTests
{
    private const string VisitsTable = "Visits";
    private const string RolesTable = "Roles";
    private const string DataTypesTable = "DataTypes";
    private const string MenuTable = "Menu";
    private const string CrudRightTypesTable = "CrudRightTypes";
    private const string UserName = "tester";
    private const string RoleKey = "Admin";

    private const int RolesDtId = 1;
    private const int DataTypesDtId = 2;
    private const int MenuDtId = 3;
    private const int CrudRightsDtId = 4;

    [Fact]
    public async Task Get_WithTheViewRight_CallsTheEndpoint()
    {
        Mock<IUserRightsRepository> repo = Repo(viewRight: true, crudRight: false);

        (object? result, bool endpointCalled) = await Invoke(new TableRightsFilter<VisitModel>(), HttpMethods.Get, repo);

        Assert.True(endpointCalled);
        Assert.Equal("the endpoint answered", result);
    }

    [Fact]
    public async Task Get_WithoutTheViewRight_AnswersBadRequest_AndLeavesTheEndpointAlone()
    {
        Mock<IUserRightsRepository> repo = Repo(viewRight: false, crudRight: true);

        (object? result, bool endpointCalled) = await Invoke(new TableRightsFilter<VisitModel>(), HttpMethods.Get, repo);

        Assert.False(endpointCalled);
        AssertBadRequest(result);
    }

    [Fact]
    public async Task Post_WithTheViewRightOnly_AnswersBadRequest()
    {
        Mock<IUserRightsRepository> repo = Repo(viewRight: true, crudRight: false);

        (object? result, bool endpointCalled) = await Invoke(new TableRightsFilter<VisitModel>(), HttpMethods.Post, repo);

        Assert.False(endpointCalled);
        AssertBadRequest(result);
    }

    [Theory]
    [InlineData("POST", ECrudOperationType.Create)]
    [InlineData("PUT", ECrudOperationType.Update)]
    [InlineData("DELETE", ECrudOperationType.Delete)]
    public async Task ChangingMethod_ChecksTheCrudRightOfThatOperation(string method,
        ECrudOperationType crudOperationType)
    {
        Mock<IUserRightsRepository> repo = Repo(viewRight: true, crudRight: true);

        (_, bool endpointCalled) = await Invoke(new TableRightsFilter<VisitModel>(), method, repo);

        Assert.True(endpointCalled);
        repo.Verify(
            r => r.CheckTableCrudRight(RolesDtId, RoleKey, DataTypesDtId, VisitsTable, CrudRightsDtId,
                crudOperationType, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData("POST")]
    [InlineData("DELETE")]
    public async Task ViewOnly_ChecksTheViewRight_EvenForAChangingMethod(string method)
    {
        Mock<IUserRightsRepository> repo = Repo(viewRight: true, crudRight: false);

        (_, bool endpointCalled) = await Invoke(new TableRightsFilter<VisitModel>(true), method, repo);

        Assert.True(endpointCalled);
        repo.Verify(
            r => r.CheckTableViewRight(RolesDtId, RoleKey, DataTypesDtId, VisitsTable, MenuDtId,
                It.IsAny<CancellationToken>()), Times.Once);
        repo.Verify(
            r => r.CheckTableCrudRight(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(),
                It.IsAny<int>(), It.IsAny<ECrudOperationType>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    // a table that DataTypes does not know cannot be checked at all, so the request is refused
    [Fact]
    public async Task UnregisteredTable_AnswersBadRequest()
    {
        Mock<IUserRightsRepository> repo = Repo(viewRight: true, crudRight: true);
        repo.Setup(r => r.KeyByTableName(VisitsTable, It.IsAny<CancellationToken>())).ReturnsAsync((string?)null);

        (object? result, bool endpointCalled) = await Invoke(new TableRightsFilter<VisitModel>(), HttpMethods.Get, repo);

        Assert.False(endpointCalled);
        AssertBadRequest(result);
    }

    private static void AssertBadRequest(object? result)
    {
        var statusCodeResult = Assert.IsAssignableFrom<IStatusCodeHttpResult>(result);
        Assert.Equal(StatusCodes.Status400BadRequest, statusCodeResult.StatusCode);
    }

    private static Mock<IUserRightsRepository> Repo(bool viewRight, bool crudRight)
    {
        var repo = new Mock<IUserRightsRepository>();

        repo.Setup(r => r.KeyByTableName(VisitsTable, It.IsAny<CancellationToken>())).ReturnsAsync(VisitsTable);
        repo.Setup(r => r.GetDataTypeIdByKey(RolesTable, It.IsAny<CancellationToken>())).ReturnsAsync(RolesDtId);
        repo.Setup(r => r.GetDataTypeIdByKey(DataTypesTable, It.IsAny<CancellationToken>()))
            .ReturnsAsync(DataTypesDtId);
        repo.Setup(r => r.GetDataTypeIdByKey(MenuTable, It.IsAny<CancellationToken>())).ReturnsAsync(MenuDtId);
        repo.Setup(r => r.GetDataTypeIdByKey($"{DataTypesTable}{CrudRightTypesTable}", It.IsAny<CancellationToken>()))
            .ReturnsAsync(CrudRightsDtId);

        repo.Setup(r => r.CheckTableViewRight(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(),
            It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).ReturnsAsync(viewRight);
        repo.Setup(r => r.CheckTableCrudRight(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(),
                It.IsAny<string>(), It.IsAny<int>(), It.IsAny<ECrudOperationType>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Result<bool>)crudRight);

        return repo;
    }

    private static async Task<(object? Result, bool EndpointCalled)> Invoke<TEntity>(TableRightsFilter<TEntity> filter,
        string method, Mock<IUserRightsRepository> repo) where TEntity : class
    {
        var databaseAbstraction = new Mock<IDatabaseAbstraction>();
        databaseAbstraction.Setup(d => d.GetTableName<VisitModel>()).Returns(VisitsTable);
        databaseAbstraction.Setup(d => d.GetTableName<Role>()).Returns(RolesTable);
        databaseAbstraction.Setup(d => d.GetTableName<DataType>()).Returns(DataTypesTable);
        databaseAbstraction.Setup(d => d.GetTableName<MenuItem>()).Returns(MenuTable);
        databaseAbstraction.Setup(d => d.GetTableName<CrudRightType>()).Returns(CrudRightTypesTable);

        var currentUser = new Mock<ICurrentUser>();
        currentUser.SetupGet(u => u.Name).Returns(UserName);
        currentUser.SetupGet(u => u.Roles).Returns([RoleKey]);

        var services = new ServiceCollection();
        services.AddSingleton(repo.Object);
        services.AddSingleton(databaseAbstraction.Object);
        services.AddSingleton(currentUser.Object);
        services.AddSingleton(typeof(ILogger<>), typeof(NullLogger<>));

        await using ServiceProvider provider = services.BuildServiceProvider();

        var httpContext = new DefaultHttpContext { RequestServices = provider };
        httpContext.Request.Method = method;

        bool endpointCalled = false;
        object? result = await filter.InvokeAsync(EndpointFilterInvocationContext.Create(httpContext), _ =>
        {
            endpointCalled = true;
            return ValueTask.FromResult<object?>("the endpoint answered");
        });

        return (result, endpointCalled);
    }
}
