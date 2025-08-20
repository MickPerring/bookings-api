using BookingsApi.Models.Entities.Listings;
using BookingsApi.Models.Enums;

namespace BookingsApi.Interfaces.Services;

public interface IListingService
{
    ListingVM? Get(int id);
    IEnumerable<ListingVM> GetAll(ListingCategory? category);
}
