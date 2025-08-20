using BookingsApi.Extensions;
using BookingsApi.Interfaces.Repositories;
using BookingsApi.Interfaces.Services;
using BookingsApi.Models.Entities.Bookings;
using BookingsApi.Models.Entities.Bookings.AccomodationBooking;
using BookingsApi.Models.Entities.Bookings.TransportationBooking;
using BookingsApi.Models.Entities.Listings;
using BookingsApi.Models.Entities.Vehicles;
using BookingsApi.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace BookingsApi.Services;

public class BookingService : IBookingService
{
    private readonly IAccomodationBookingRepository _accomodationBookingRepository;
    private readonly ITransportationBookingRepository _transportationBookingRepository;
    private readonly IListingRepository _listingRepository;
    private readonly IVehicleRepository _vehicleRepository;

    public BookingService(
        IAccomodationBookingRepository accomodationBookingRepository,
        ITransportationBookingRepository transportationBookingRepository,
        IListingRepository listingRepository,
        IVehicleRepository vehicleRepository)
    {
        _accomodationBookingRepository = accomodationBookingRepository;
        _transportationBookingRepository = transportationBookingRepository;
        _listingRepository = listingRepository;
        _vehicleRepository = vehicleRepository;
    }

    public AccomodationBookingVM BookAccomodation(CreateAccomodationBookingRequest request)
    {
        ValidateRequest(request, true);

        var listing = _listingRepository.Get(request.ListingId) ?? throw new ValidationException($"Accomodation with Listing ID '{request.ListingId}' not found.");

        var total = CalculateAccomodationTotal(listing, request.BookingStartDate, request.BookingEndDate!.Value);

        var booking = new AccomodationBooking(listing, request, total);

        _accomodationBookingRepository.Create(booking);

        return new AccomodationBookingVM(booking);
    }

    public TransportationBookingVM BookTransportation(CreateTransportationBookingRequest request)
    {
        ValidateRequest(request, false);

        var vehicle = _vehicleRepository.Get(request.VehicleId) ?? throw new ValidationException($"Transportation with Vehicle ID '{request.VehicleId}' not found.");

        var total = CalculateTransportationTotal(vehicle, request.BookingStartDate, request.BookingEndDate);

        var booking = new TransportationBooking(vehicle, request, total);

        _transportationBookingRepository.Create(booking);

        return new TransportationBookingVM(booking);
    }

    public AccomodationBookingVM? UpdateAccomodationBooking(int id, UpdateBookingRequest request)
    {
        ValidateRequest(request, true);

        var booking = _accomodationBookingRepository.Get(id);

        if (booking == null)
            return null;

        UpdateBookingDetails(booking, request);

        booking.BookingTotal = CalculateAccomodationTotal(booking.Listing, request.BookingStartDate, request.BookingEndDate!.Value);

        _accomodationBookingRepository.Update(booking, id);

        return new AccomodationBookingVM(booking);
    }

    public TransportationBookingVM? UpdateTransportationBooking(int id, UpdateBookingRequest request)
    {
        ValidateRequest(request, true);

        var booking = _transportationBookingRepository.Get(id);

        if (booking == null)
            return null;

        UpdateBookingDetails(booking, request);

        booking.BookingTotal = CalculateTransportationTotal(booking.Vehicle, request.BookingStartDate, request.BookingEndDate!.Value);

        _transportationBookingRepository.Update(booking, id);

        return new TransportationBookingVM(booking);
    }

    public BookingVM? Get(int id)
    {
        var booking = _accomodationBookingRepository.Get(id) as BookingBase
            ?? _transportationBookingRepository.Get(id);

        if (booking == null)
            return null;

        return new BookingVM(booking);
    }

    public IEnumerable<BookingVM> List(string customerMobileNumber)
    {
        var bookings = _accomodationBookingRepository.List(customerMobileNumber)
            .Cast<BookingBase>()
            .Concat(_transportationBookingRepository.List(customerMobileNumber));

        return bookings.Select(x => new BookingVM(x));
    }

    public BookingVM? Update(int id, UpdateBookingRequest request)
    {
        ValidateRequest(request, true);

        var booking = _accomodationBookingRepository.Get(id) as BookingBase
            ?? _transportationBookingRepository.Get(id);

        if (booking == null)
            return null;

        UpdateBookingDetails(booking, request);

        if (booking is TransportationBooking tb)
        {
            booking.BookingTotal = CalculateTransportationTotal(tb.Vehicle, request.BookingStartDate, request.BookingEndDate);
            _transportationBookingRepository.Update(tb, id);
        }
        else if (booking is AccomodationBooking ab)
        {
            booking.BookingTotal = CalculateAccomodationTotal(ab.Listing, request.BookingStartDate, request.BookingEndDate!.Value);
            _accomodationBookingRepository.Update(ab, id);
        }

        return new BookingVM(booking);
    }

    public BookingVM? UpdateStatus(int id, BookingStatus status)
    {
        var booking = _accomodationBookingRepository.Get(id) as BookingBase
            ?? _transportationBookingRepository.Get(id);

        if (booking == null)
            return null;

        booking.BookingStatus = status;

        if (booking is TransportationBooking tb)
        {
            _transportationBookingRepository.Update(tb, id);
        }
        else if (booking is AccomodationBooking ab)
        {
            _accomodationBookingRepository.Update(ab, id);
        }

        return new BookingVM(booking);
    }

    public void Delete(int id)
    {
        _accomodationBookingRepository.Delete(id);
        _transportationBookingRepository.Delete(id);
    }

    private static void ValidateRequest(UpdateBookingRequest request, bool endDateRequired)
    {
        if (request.BookingStartDate.Date < DateTime.UtcNow)
        {
            throw new ValidationException("Booking start date cannot be in the past.");
        }

        if (endDateRequired && request.BookingEndDate is null)
        {
            throw new ValidationException("Booking requires an end date.");
        }

        if (request.BookingEndDate is not null && request.BookingStartDate >= request.BookingEndDate)
        {
            throw new ValidationException("Booking start date cannot be after booking end date.");
        }
    }

    private static decimal CalculateAccomodationTotal(Listing listing, DateTime startDate, DateTime endDate)
    {
        var rentalDays = startDate.GetDaysBetween(endDate);
        return listing.DailyRate * rentalDays;
    }

    private static decimal CalculateTransportationTotal(Vehicle vehicle, DateTime startDate, DateTime? endDate)
    {
        switch (vehicle.RateType)
        {
            case TransportationRateType.Daily:
                if (!endDate.HasValue)
                    throw new ValidationException($"Transportation options charged at a daily rate must have a booking end date specified.");
                if (!vehicle.Rate.HasValue)
                    throw new Exception($"Transportation options charged at a daily rate must have a booking rate.");

                var rentalDays = startDate.GetDaysBetween(endDate!.Value);
                return (vehicle.BaseFee ?? 0) + vehicle.Rate!.Value * rentalDays;
            case TransportationRateType.Hourly:
                if (!endDate.HasValue)
                    throw new ValidationException($"Transportation options charged at an hourly rate must have a booking end date specified.");
                if (!vehicle.Rate.HasValue)
                    throw new Exception($"Transportation options charged at an hourly rate must have a booking rate.");

                var rentalHours = startDate.GetHoursBetween(endDate!.Value);
                return (vehicle.BaseFee ?? 0) + vehicle.Rate!.Value * rentalHours;
            default:
                var total = vehicle.BaseFee ?? throw new Exception($"Transportation options not charged at an hourly or daily rate must have a base fee.");
                return total;
        }
    }

    private static void UpdateBookingDetails(BookingBase booking, UpdateBookingRequest request)
    {
        if (booking.BookingStatus != BookingStatus.Pending)
            throw new ValidationException("Can only update bookings that have not yet been confirmed");

        booking.CustomerMobileNumber = request.CustomerMobileNumber;
        booking.CustomerFirstName = request.CustomerFirstName;
        booking.CustomerLastName = request.CustomerLastName;
        booking.BookingStartDate = request.BookingStartDate;
        booking.BookingEndDate = request.BookingEndDate;
    }
}
