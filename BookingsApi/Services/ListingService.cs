using BookingsApi.Interfaces.Repositories;
using BookingsApi.Interfaces.Services;
using BookingsApi.Models.Entities.Listings;
using BookingsApi.Models.Enums;

namespace BookingsApi.Services;

public class ListingService : IListingService
{
    private readonly IListingRepository _listingRepository;

    public ListingService(IListingRepository listingRepository)
    {
        _listingRepository = listingRepository;
    }

    public ListingVM? Get(int id)
    {
        var listing = _listingRepository.Get(id);

        return listing != null ? new ListingVM(listing) : null;
    }

    public IEnumerable<ListingVM> GetAll(ListingCategory? category)
    {
        var listings = _listingRepository.GetAll(category);

        return listings.Select(x => new ListingVM(x));
    }
}
