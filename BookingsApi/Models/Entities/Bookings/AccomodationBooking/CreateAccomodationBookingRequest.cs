namespace BookingsApi.Models.Entities.Bookings.AccomodationBooking;

public class CreateAccomodationBookingRequest : UpdateBookingRequest
{
    public int ListingId { get; set; }
}
