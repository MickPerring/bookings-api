using BookingsApi.Extensions;
using BookingsApi.Models.Enums;
using Microsoft.OpenApi.Extensions;

namespace BookingsApi.Models.Entities.Vehicles;

public class VehicleVM
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string TransportationCategory { get; set; }
    public string? StartLocation { get; set; }
    public string? EndLocation { get; set; }
    public string? Rate { get; set; }
    public string? BaseFee { get; set; }
    public string? Deposit { get; set; }

    public VehicleVM(Vehicle vehicle)
    {
        Id = vehicle.Id;
        Title = vehicle.Title;
        Description = vehicle.Description;
        TransportationCategory = vehicle.TransportationCategory.GetDisplayName();
        StartLocation = vehicle.StartLocation;
        EndLocation = vehicle.EndLocation;
        Rate = vehicle.Rate.HasValue ? string.Format("R{0:F2} {1}", vehicle.Rate, vehicle.RateType.RateString()) : null;
        BaseFee = vehicle.BaseFee.HasValue ? string.Format("R{0:F2}", vehicle.BaseFee) : null;
        Deposit = vehicle.Deposit.HasValue ? string.Format("R{0:F2}", vehicle.Deposit) : null;
    }
}
