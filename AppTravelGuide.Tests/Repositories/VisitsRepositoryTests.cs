using AppTravelGuide.Infrastructure.Repositories;
using TravelGuideCore.Domain.MotorcycleModels;
using Xunit;

namespace AppTravelGuide.Tests.Repositories;

// The motorcycle picker of the visit form shows the key and whatever the CLI's Motorcycles editor filled in.
public sealed class VisitsRepositoryTests
{
    [Fact]
    public void GetDescription_JoinsTheFilledInFields()
    {
        var motorcycle = new MotorcycleModel
        {
            MotorcycleKey = "Versys",
            Manufacturer = "Kawasaki",
            Model = "Versys 650",
            ReleaseYear = 2018,
            StateNumber = "AA-123-BB"
        };

        Assert.Equal("Kawasaki Versys 650 2018 AA-123-BB", VisitsRepository.GetDescription(motorcycle));
    }

    [Fact]
    public void GetDescription_SkipsTheEmptyFieldsAndAZeroYear()
    {
        var motorcycle = new MotorcycleModel { MotorcycleKey = "Versys", Manufacturer = "Kawasaki", Model = " " };

        Assert.Equal("Kawasaki", VisitsRepository.GetDescription(motorcycle));
    }

    [Fact]
    public void GetDescription_WithNothingFilledIn_IsNull()
    {
        Assert.Null(VisitsRepository.GetDescription(new MotorcycleModel { MotorcycleKey = "Versys" }));
    }
}
