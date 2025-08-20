using BookingsApi.Models.Enums;

namespace BookingsApi.Extensions;

public static class EnumExtensions
{
    public static string RateString(this TransportationRateType? rateType)
    {
        return rateType switch
        {
            TransportationRateType.Daily => "/ day",
            TransportationRateType.Hourly => "/ hour",
            _ => "",
        };
    }
}
