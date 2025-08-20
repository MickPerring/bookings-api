using BookingsApi.Models.Entities.Vehicles;

namespace BookingsApi.Models.Entities.Bookings.TransportationBooking;

public class TransportationBookingVM : BookingVM
{
    public VehicleVM Vehicle { get; set; }

    public TransportationBookingVM(TransportationBooking booking) : base(booking)
    {
        Vehicle = new VehicleVM(booking.Vehicle);
    }
}
