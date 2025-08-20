using BookingsApi.Interfaces.Services;
using BookingsApi.Models.Entities.Vehicles;
using BookingsApi.Models.Enums;
using Microsoft.AspNetCore.Mvc;

namespace BookingsApi.Controllers;

[ApiController]
[Route("api/v1/vehicles")]
public class VehiclesController : ControllerBase
{
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(VehicleVM), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<VehicleVM> Get([FromServices] IVehicleService service, [FromRoute] int id)
    {
        var result = service.Get(id);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpGet("")]
    [ProducesResponseType(typeof(IEnumerable<VehicleVM>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<VehicleVM>> Get([FromServices] IVehicleService service, [FromQuery] TransportationCategory? category)
    {
        return Ok(service.GetAll(category));
    }
}
