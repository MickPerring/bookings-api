namespace BookingsApi.Models.Entities.Bookings.TransportationBooking;

public class CreateTransportationBookingRequest : UpdateBookingRequest
{
    public int VehicleId { get; set; }
}
