using Microsoft.OpenApi.Extensions;

namespace BookingsApi.Models.Entities.Bookings;

public class BookingVM
{
    public int Id { get; set; }
    public string CustomerMobileNumber { get; set; }
    public string CustomerFirstName { get; set; }
    public string CustomerLastName { get; set; }
    public string ReferenceNumber { get; set; }
    public string BookingCategory { get; set; }
    public string BookingStatus { get; set; }
    public string BookingTotal { get; set; }
    public string? BookingDeposit { get; set; }
    public DateTime BookingStartDate { get; set; }
    public DateTime? BookingEndDate { get; set; }

    public BookingVM(BookingBase booking)
    {
        Id = booking.Id;
        CustomerMobileNumber = booking.CustomerMobileNumber;
        CustomerFirstName = booking.CustomerFirstName;
        CustomerLastName = booking.CustomerLastName;
        ReferenceNumber = booking.ReferenceNumber;
        BookingCategory = booking.BookingCategory.GetDisplayName();
        BookingStatus = booking.BookingStatus.GetDisplayName();
        BookingTotal = string.Format("R{0:F2}", booking.BookingTotal);
        BookingDeposit = booking.BookingDeposit.HasValue ? string.Format("R{0:F2}", booking.BookingDeposit) : null;
        BookingStartDate = booking.BookingStartDate;
        BookingEndDate = booking.BookingEndDate;
    }
}
