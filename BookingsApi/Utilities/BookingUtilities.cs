using BookingsApi.Models.Enums;

namespace BookingsApi.Utilities;

public static class BookingUtilities
{
    public static string GenerateReferenceNumber(BookingCategory bookingCategory)
    {
        var date = DateTime.Today.ToString("ddMMyy");
        var counter = Guid.NewGuid().ToString().Substring(26, 6).ToUpper();

        var abreviation = bookingCategory switch
        {
            BookingCategory.Accomodation => "ACC",
            BookingCategory.Transportation => "TRA",
            _ => "REF"
        };

        return $"{abreviation}{date}-{counter}";
    }
}
