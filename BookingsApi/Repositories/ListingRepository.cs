using BookingsApi.Interfaces.Repositories;
using BookingsApi.Models.Entities.Listings;
using BookingsApi.Models.Enums;

namespace BookingsApi.Repositories;

public class ListingRepository : IListingRepository
{
    private readonly List<Listing> _listings;

    public ListingRepository()
    {
        _listings = SeedListings();
    }

    public Listing? Get(int id)
    {
        return _listings.FirstOrDefault(x => x.Id == id);
    }

    public IEnumerable<Listing> GetAll(ListingCategory? category = null)
    {
        if (category is null)
            return _listings;
        else
            return _listings.Where(x => x.Category == category);
    }

    private static List<Listing> SeedListings()
    {
        return new List<Listing>()
        {
            new Listing
            {
                Id = 1,
                Category = ListingCategory.Hotel,
                Title = "Onyx Hotel Penthouse",
                Description = "Penthouse at the Onyx Hotel",
                Rooms = 5,
                Beds = 5,
                Bathrooms = 7,
                DailyRate = 15000,
                Deposit = 25000
            },
            new Listing
            {
                Id = 2,
                Category = ListingCategory.Hotel,
                Title = "Rat Hotel",
                Description = "Premium room at the Rat Hotel. Might have a few rats...",
                Rooms = 1,
                Beds = 1,
                Bathrooms = 1,
                DailyRate = 150
            },
            new Listing
            {
                Id = 3,
                Category = ListingCategory.Private,
                Title = "12 Alexander Crescent",
                Description = "A luxurious villa in the City-Ville Heights",
                Rooms = 12,
                Beds = 15,
                Bathrooms = 10,
                DailyRate = 35000,
                Deposit = 50000
            },
            new Listing
            {
                Id = 4,
                Category = ListingCategory.Private,
                Title = "Unit 18, 145 Jester Way",
                Description = "A small but unique studio apartement in the heart of City-Ville",
                Rooms = 0.5m,
                Beds = 1,
                Bathrooms = 1,
                DailyRate = 232.5m,
                Deposit = 300
            },
            new Listing
            {
                Id = 5,
                Category = ListingCategory.Shared,
                Title = "Dude's BackPackers",
                Description = "A bed on which to lay down your head, a space to share with others the life you've lead",
                Rooms = 0,
                Beds = 1,
                Bathrooms = 1,
                DailyRate = 50
            }
        };
    }
}
