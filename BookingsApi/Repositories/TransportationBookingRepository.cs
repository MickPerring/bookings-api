using BookingsApi.Interfaces.Repositories;
using BookingsApi.Models.Entities.Bookings.TransportationBooking;

namespace BookingsApi.Repositories;

public class TransportationBookingRepository : BookingRepository<TransportationBooking>, ITransportationBookingRepository
{
}
