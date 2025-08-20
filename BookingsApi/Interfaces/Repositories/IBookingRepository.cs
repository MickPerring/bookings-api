using BookingsApi.Models.Entities.Bookings.TransportationBooking;

namespace BookingsApi.Interfaces.Repositories;

public interface IBookingRepository<TBooking>
{
    TBooking? Get(int id);
    IEnumerable<TBooking> List(string customerMobileNumber);
    void Create(TBooking booking);
    void Update(TBooking booking, int id);
    void Delete(int id);
}
