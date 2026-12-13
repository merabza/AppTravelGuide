using BackendCarcass.Application;
using BackendCarcass.Application.Repositories;

namespace AppTravelGuide.Infrastructure.Repositories;

//Carcass-ის /masterdata TravelGuide-ის კონტექსტით: ICarcassApplicationDbContext DI-ში TravelGuideDbContext-ზე
//გადამისამართდება (AddTravelGuideDatabase), ამიტომ ცხრილებს მის მოდელში ეძებს
public sealed class TravelGuideMasterDataRepository : CarcassMasterDataRepository
{
    // ReSharper disable once ConvertToPrimaryConstructor
    public TravelGuideMasterDataRepository(ICarcassApplicationDbContext context) : base(context)
    {
    }
}
