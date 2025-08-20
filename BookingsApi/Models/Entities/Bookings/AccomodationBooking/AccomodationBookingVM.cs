using BookingsApi.Models.Entities.Listings;

namespace BookingsApi.Models.Entities.Bookings.AccomodationBooking;

public class AccomodationBookingVM : BookingVM
{
    public ListingVM Listing { get; set; }

    public AccomodationBookingVM(AccomodationBooking booking) : base(booking)
    {
        Listing = new ListingVM(booking.Listing);
    }
}
