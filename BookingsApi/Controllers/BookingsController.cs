using BookingsApi.Interfaces.Services;
using BookingsApi.Models.Entities.Bookings;
using BookingsApi.Models.Entities.Bookings.AccomodationBooking;
using BookingsApi.Models.Entities.Bookings.TransportationBooking;
using BookingsApi.Models.Entities.Vehicles;
using BookingsApi.Models.Enums;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace BookingsApi.Controllers;

[ApiController]
[Route("api/v1/bookings")]
public class BookingsController : ControllerBase
{
    [HttpPost("accomodation")]
    [ProducesResponseType(typeof(VehicleVM), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<VehicleVM> BookAccomodation([FromServices] IBookingService service, [FromBody] CreateAccomodationBookingRequest request)
    {
        var result = service.BookAccomodation(request);

        return Ok(result);
    }

    [HttpPost("transportation")]
    [ProducesResponseType(typeof(VehicleVM), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<VehicleVM> BookTransportation([FromServices] IBookingService service, [FromBody] CreateTransportationBookingRequest request)
    {
        var result = service.BookTransportation(request);

        return Ok(result);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(VehicleVM), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<VehicleVM> Get([FromServices] IBookingService service, [FromRoute] int id)
    {
        var result = service.Get(id);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpGet("")]
    [ProducesResponseType(typeof(VehicleVM), StatusCodes.Status200OK)]
    public ActionResult<VehicleVM> List([FromServices] IBookingService service, [FromQuery, Required] string customerMobileNumber)
    {
        var result = service.List(customerMobileNumber);

        return Ok(result);
    }

    [HttpPatch("{id}")]
    [ProducesResponseType(typeof(VehicleVM), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<VehicleVM> Update([FromServices] IBookingService service, [FromRoute] int id, [FromBody] UpdateBookingRequest request)
    {
        var result = service.Update(id, request);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPatch("{id}/status")]
    [ProducesResponseType(typeof(VehicleVM), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<VehicleVM> Update([FromServices] IBookingService service, [FromRoute] int id, [FromQuery] BookingStatus status)
    {
        var result = service.UpdateStatus(id, status);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(VehicleVM), StatusCodes.Status204NoContent)]
    public ActionResult<VehicleVM> Delete([FromServices] IBookingService service, [FromRoute] int id)
    {
        service.Delete(id);

        return NoContent();
    }
}
