using BookingsApi.Models.Entities.Listings;
using BookingsApi.Models.Enums;

namespace BookingsApi.Interfaces.Repositories;

public interface IListingRepository
{
    Listing? Get(int id);
    IEnumerable<Listing> GetAll(ListingCategory? category = null);
}
