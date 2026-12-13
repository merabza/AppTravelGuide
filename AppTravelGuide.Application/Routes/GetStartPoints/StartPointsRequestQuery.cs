using System.Collections.Generic;
using AppTravelGuideShared.Contracts.Models;
using SystemTools.Application.Abstractions.Messaging;

namespace AppTravelGuide.Application.Routes.GetStartPoints;

//მდებარეობიანი საწყისი წერტილები სახელით დალაგებული
public sealed class StartPointsRequestQuery : IQuery<List<StartPointModel>>;
