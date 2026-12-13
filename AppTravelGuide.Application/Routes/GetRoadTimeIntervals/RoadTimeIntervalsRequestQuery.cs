using System.Collections.Generic;
using AppTravelGuideShared.Contracts.Models;
using SystemTools.Application.Abstractions.Messaging;

namespace AppTravelGuide.Application.Routes.GetRoadTimeIntervals;

//გზის დროის ინტერვალები MinDistanceTimes-იდან: ერთი მნიშვნელობიდან მომდევნომდე, ბოლო — ზედა ზღვრის გარეშე
public sealed class RoadTimeIntervalsRequestQuery : IQuery<List<RoadTimeIntervalModel>>;
