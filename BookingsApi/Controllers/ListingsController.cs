using BookingsApi.Interfaces.Services;
using BookingsApi.Models.Entities.Listings;
using BookingsApi.Models.Enums;
using Microsoft.AspNetCore.Mvc;

namespace BookingsApi.Controllers;

[ApiController]
[Route("api/v1/listings")]
public class ListingsController : ControllerBase
{
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ListingVM), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<ListingVM> Get([FromServices] IListingService service, [FromRoute] int id)
    {
        var result = service.Get(id);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpGet("")]
    [ProducesResponseType(typeof(IEnumerable<ListingVM>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<ListingVM>> Get([FromServices] IListingService service, [FromQuery] ListingCategory? category)
    {
        return Ok(service.GetAll(category));
    }
}
