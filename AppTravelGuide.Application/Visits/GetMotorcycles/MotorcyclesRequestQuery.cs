using System.Collections.Generic;
using AppTravelGuideShared.Contracts.Models;
using SystemTools.Application.Abstractions.Messaging;

namespace AppTravelGuide.Application.Visits.GetMotorcycles;

//მოტოციკლები გასაღებით დალაგებული (ვიზიტის ფორმის ამრჩევი)
public sealed class MotorcyclesRequestQuery : IQuery<List<MotorcycleListItemModel>>;
