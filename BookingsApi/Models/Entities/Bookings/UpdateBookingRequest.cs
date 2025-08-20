namespace BookingsApi.Models.Entities.Bookings;

public class UpdateBookingRequest
{
    public required string CustomerMobileNumber { get; set; }
    public required string CustomerFirstName { get; set; }
    public required string CustomerLastName { get; set; }
    public DateTime BookingStartDate { get; set; }
    public DateTime? BookingEndDate { get; set; }
}
