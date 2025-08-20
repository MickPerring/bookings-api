using BookingsApi.Common;
using BookingsApi.Models.Enums;
using BookingsApi.Utilities;
using System.Diagnostics.CodeAnalysis;

namespace BookingsApi.Models.Entities.Bookings;

public abstract class BookingBase : EntityBase
{
    private static int _nextId = 1;

    public required string CustomerMobileNumber { get; set; }
    public required string CustomerFirstName { get; set; }
    public required string CustomerLastName { get; set; }
    public required string ReferenceNumber { get; set; }
    public BookingCategory BookingCategory { get; set; }
    public BookingStatus BookingStatus { get; set; }
    public decimal BookingTotal { get; set; }
    public decimal? BookingDeposit { get; set; }
    public DateTime BookingStartDate { get; set; }
    public DateTime? BookingEndDate { get; set; }

    [SetsRequiredMembers]
    protected BookingBase(UpdateBookingRequest request, BookingCategory bookingCategory, decimal total, decimal? deposit)
    {
        Id = _nextId++;

        CustomerMobileNumber = request.CustomerMobileNumber;
        CustomerFirstName = request.CustomerFirstName;
        CustomerLastName = request.CustomerLastName;
        ReferenceNumber = BookingUtilities.GenerateReferenceNumber(bookingCategory);
        BookingCategory = bookingCategory;
        BookingStatus = BookingStatus.Pending;
        BookingTotal = total;
        BookingDeposit = deposit;
        BookingStartDate = request.BookingStartDate;
        BookingEndDate = request.BookingEndDate;
        CreatedAt = DateTime.UtcNow;
    }
}
