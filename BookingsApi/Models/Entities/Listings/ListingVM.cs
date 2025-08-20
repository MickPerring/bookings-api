using Microsoft.OpenApi.Extensions;

namespace BookingsApi.Models.Entities.Listings;

public class ListingVM
{
    public int Id { get; set; }
    public string Category { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public decimal Rooms { get; set; }
    public int Beds { get; set; }
    public int Bathrooms { get; set; }
    public string DailyRate { get; set; }
    public string? Deposit { get; set; }

    public ListingVM(Listing listing)
    {
        Id = listing.Id;
        Category = listing.Category.GetDisplayName();
        Title = listing.Title;
        Description = listing.Description;
        Rooms = listing.Rooms;
        Beds = listing.Beds;
        Bathrooms = listing.Bathrooms;
        DailyRate = string.Format("R{0:F2}", listing.DailyRate);
        Deposit = listing.Deposit.HasValue ? string.Format("R{0:F2}", listing.Deposit) : null;
    }
}
