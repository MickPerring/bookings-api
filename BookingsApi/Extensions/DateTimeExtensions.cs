namespace BookingsApi.Extensions;

public static class DateTimeExtensions
{
    public static int GetDaysBetween(this DateTime startDate, DateTime endDate)
    {
        return (int)Math.Ceiling((endDate - startDate).TotalDays);
    }

    public static int GetHoursBetween(this DateTime startDate, DateTime endDate)
    {
        return (int)Math.Ceiling((endDate - startDate).TotalDays);
    }
}
