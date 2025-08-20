using BookingsApi.Common;
using BookingsApi.Models.Enums;

namespace BookingsApi.Models.Entities.Listings;

public class Listing : EntityBase
{
    public required ListingCategory Category { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required decimal Rooms { get; set; }
    public required int Beds { get; set; }
    public required int Bathrooms { get; set; }
    public required decimal DailyRate { get; set; }
    public decimal? Deposit { get; set; }
}
