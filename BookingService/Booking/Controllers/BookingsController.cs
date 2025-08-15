using Booking.Models;
using Booking.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Booking.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BookingsController(IBookingService bookingService) : ControllerBase
{
    private readonly IBookingService _bookingService = bookingService;

    [HttpPost]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateBookingRequest request)
    {
        if (request is null)
            return BadRequest("Invalid booking request.");

        var result = await _bookingService.CreateBookingAsync(request);

        if (!result.Success)
            return BadRequest(result.Error ?? "An error occurred while creating the booking.");



        return Ok(result);


    }
}
