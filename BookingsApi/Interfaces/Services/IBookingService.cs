using BookingsApi.Models.Entities.Bookings;
using BookingsApi.Models.Entities.Bookings.AccomodationBooking;
using BookingsApi.Models.Entities.Bookings.TransportationBooking;
using BookingsApi.Models.Enums;

namespace BookingsApi.Interfaces.Services;

public interface IBookingService
{
    AccomodationBookingVM BookAccomodation(CreateAccomodationBookingRequest request);
    TransportationBookingVM BookTransportation(CreateTransportationBookingRequest request);
    AccomodationBookingVM? UpdateAccomodationBooking(int id, UpdateBookingRequest request);
    TransportationBookingVM? UpdateTransportationBooking(int id, UpdateBookingRequest request);
    BookingVM? Get(int id);
    IEnumerable<BookingVM> List(string customerMobileNumber);
    BookingVM? Update(int id, UpdateBookingRequest request);
    BookingVM? UpdateStatus(int id, BookingStatus status);
    void Delete(int id);
}
