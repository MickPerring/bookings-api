using BookingsApi.Interfaces.Repositories;
using BookingsApi.Models.Entities.Bookings.AccomodationBooking;

namespace BookingsApi.Repositories;

public class AccomodationBookingRepository : BookingRepository<AccomodationBooking>, IAccomodationBookingRepository
{
}
