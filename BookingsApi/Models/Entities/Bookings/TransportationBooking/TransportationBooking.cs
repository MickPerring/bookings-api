using BookingsApi.Models.Entities.Vehicles;
using BookingsApi.Models.Enums;
using System.Diagnostics.CodeAnalysis;

namespace BookingsApi.Models.Entities.Bookings.TransportationBooking;

public class TransportationBooking : BookingBase
{
    public required Vehicle Vehicle { get; set; }

    [SetsRequiredMembers]
    public TransportationBooking(Vehicle vehicle, CreateTransportationBookingRequest request, decimal total)
        : base(request, BookingCategory.Transportation, total, vehicle.Deposit)
    {
        Vehicle = vehicle;
    }
}
