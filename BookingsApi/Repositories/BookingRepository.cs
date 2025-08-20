using BookingsApi.Interfaces.Repositories;
using BookingsApi.Models.Entities.Bookings;

namespace BookingsApi.Repositories;

public class BookingRepository<TBooking> : IBookingRepository<TBooking> where TBooking : BookingBase
{
    private readonly List<TBooking> _bookings;

    public BookingRepository()
    {
        _bookings = new List<TBooking>();
    }

    public TBooking? Get(int id)
    {
        return _bookings.FirstOrDefault(x => x.Id == id && x.DeletedAt is null);
    }

    public IEnumerable<TBooking> List(string customerMobileNumber)
    {
        return _bookings.Where(x => x.CustomerMobileNumber == customerMobileNumber && x.DeletedAt is null);
    }

    public void Create(TBooking booking)
    {
        _bookings.Add(booking);
    }

    public void Update(TBooking booking, int id)
    {
        var existingBooking = Get(id);

        if (existingBooking is null)
            return;

        existingBooking.BookingStartDate = booking.BookingStartDate;
        existingBooking.BookingEndDate = booking.BookingEndDate;
        existingBooking.BookingTotal = booking.BookingTotal;
        existingBooking.BookingStatus = booking.BookingStatus;
        existingBooking.UpdatedAt = DateTime.UtcNow;
    }

    public void Delete(int id)
    {
        var existingBooking = Get(id);

        if (existingBooking is null)
            return;

        existingBooking.DeletedAt = DateTime.UtcNow;
    }
}
