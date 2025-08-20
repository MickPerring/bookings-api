using BookingsApi.Interfaces.Repositories;
using BookingsApi.Models.Entities.Vehicles;
using BookingsApi.Models.Enums;

namespace BookingsApi.Repositories;

public class VehicleRepository : IVehicleRepository
{
    private readonly List<Vehicle> _vehicles;

    public VehicleRepository()
    {
        _vehicles = SeedVehicles();
    }

    public Vehicle? Get(int id)
    {
        return _vehicles.FirstOrDefault(x => x.Id == id);
    }

    public IEnumerable<Vehicle> GetAll(TransportationCategory? category = null)
    {
        if (category is null)
            return _vehicles;
        else
            return _vehicles.Where(x => x.TransportationCategory == category);
    }

    private static List<Vehicle> SeedVehicles()
    {
        return new List<Vehicle>()
        {
            new Vehicle
            {
                Id = 1,
                Title = "Ferrari F80",
                Description = "The most powerful road-going Ferrari ever created",
                TransportationCategory = TransportationCategory.Rental,
                StartLocation = "Ferrari Dealership, 1 Speed Way, City-Ville CBD",
                EndLocation = "Ferrari Dealership, 1 Speed Way, City-Ville CBD",
                Rate = 100000m,
                RateType = TransportationRateType.Daily,
                Deposit = 2000000m

            },
            new Vehicle
            {
                Id = 2,
                Title = "1977 Leyland Cars Mini 1000 Mark IV",
                Description = "If it's good enough for Bean, it's good enough for you. Sticky clutch.",
                TransportationCategory = TransportationCategory.Rental,
                StartLocation = "Rent-A-Cheapie, 31 Tortoise Road, Sarahmont, City-Ville",
                EndLocation = "Rent-A-Cheapie, 31 Tortoise Road, Sarahmont, City-Ville",
                Rate = 100m,
                RateType = TransportationRateType.Hourly,
                BaseFee = 200m,
                Deposit = 1000m
            },
            new Vehicle
            {
                Id = 3,
                Title = "Bus",
                Description = "City-Ville Bus Ticket",
                TransportationCategory = TransportationCategory.Public,
                BaseFee = 25m
            },
            new Vehicle
            {
                Id = 4,
                Title = "Tram",
                Description = "City-Ville Tram Ticket",
                TransportationCategory = TransportationCategory.Public,
                BaseFee = 45m
            },
            new Vehicle
            {
                Id = 5,
                Title = "Metro",
                Description = "City-Ville Metro Ticket",
                TransportationCategory = TransportationCategory.Public,
                BaseFee = 35m
            },
            new Vehicle
            {
                Id = 6,
                Title = "Donald's Drivers Private Chauffeur",
                Description = "I am a private chauffer to take you wherever you need to go. The human trafficking charges were dropped due to lack of evidence, and were bogus anyway.",
                TransportationCategory = TransportationCategory.Private,
                Rate = 10m,
                RateType = TransportationRateType.Hourly
            },
            new Vehicle
            {
                Id = 7,
                Title = "Elite Streets Helicopter Charter",
                Description = "Fly around the city in style with a private chartered helicopter. There are only two helipads we are permitted to use, but a variety of ways to get between them!",
                TransportationCategory = TransportationCategory.Private,
                StartLocation = "City-Ville International Airport, Terminal B",
                EndLocation = "Megadodo House, 42 Hitchhiker Way, City-Ville CBD",
                Rate = 10000m,
                RateType = TransportationRateType.Hourly,
                BaseFee = 2000m
            }
        };
    }
}
