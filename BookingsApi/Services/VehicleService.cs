using BookingsApi.Interfaces.Repositories;
using BookingsApi.Interfaces.Services;
using BookingsApi.Models.Entities.Vehicles;
using BookingsApi.Models.Enums;

namespace BookingsApi.Services;

public class VehicleService : IVehicleService
{
    private readonly IVehicleRepository _vehicleRepository;

    public VehicleService(IVehicleRepository VehicleRepository)
    {
        _vehicleRepository = VehicleRepository;
    }

    public VehicleVM? Get(int id)
    {
        var Vehicle = _vehicleRepository.Get(id);

        return Vehicle != null ? new VehicleVM(Vehicle) : null;
    }

    public IEnumerable<VehicleVM> GetAll(TransportationCategory? category)
    {
        var Vehicles = _vehicleRepository.GetAll(category);

        return Vehicles.Select(x => new VehicleVM(x));
    }
}
