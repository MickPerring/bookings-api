using BookingsApi.Models.Entities.Listings;
using BookingsApi.Models.Enums;
using System.Diagnostics.CodeAnalysis;

namespace BookingsApi.Models.Entities.Bookings.AccomodationBooking;

public class AccomodationBooking : BookingBase
{
    public required Listing Listing { get; set; }

    [SetsRequiredMembers]
    public AccomodationBooking(Listing listing, CreateAccomodationBookingRequest request, decimal total)
        : base(request, BookingCategory.Accomodation, total, listing.Deposit)
    {
        Listing = listing;
    }
}
