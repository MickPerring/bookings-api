using BookingsApi.Common;
using BookingsApi.Models.Enums;

namespace BookingsApi.Models.Entities.Vehicles;

public class Vehicle : EntityBase
{
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required TransportationCategory TransportationCategory { get; set; }
    public string? StartLocation { get; set; }
    public string? EndLocation { get; set; }
    public decimal? Rate { get; set; }
    public TransportationRateType? RateType { get; set; }
    public decimal? BaseFee { get; set; }
    public decimal? Deposit { get; set; }
}
