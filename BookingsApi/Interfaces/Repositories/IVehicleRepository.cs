using BookingsApi.Models.Entities.Vehicles;
using BookingsApi.Models.Enums;

namespace BookingsApi.Interfaces.Repositories;

public interface IVehicleRepository
{
    Vehicle? Get(int id);
    IEnumerable<Vehicle> GetAll(TransportationCategory? category = null);
}
