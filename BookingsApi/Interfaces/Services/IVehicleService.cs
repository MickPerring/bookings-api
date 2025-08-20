using BookingsApi.Models.Entities.Vehicles;
using BookingsApi.Models.Enums;

namespace BookingsApi.Interfaces.Services;

public interface IVehicleService
{
    VehicleVM? Get(int id);
    IEnumerable<VehicleVM> GetAll(TransportationCategory? category);
}
