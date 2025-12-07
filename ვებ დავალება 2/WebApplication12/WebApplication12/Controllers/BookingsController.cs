using Microsoft.AspNetCore.Mvc;
using WebApplication12.Models;
using WebApplication12.Services;

namespace WebApplication12.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Booking>> GetAll() =>
            Ok(_bookingService.GetAllBookings());

        [HttpPost]
        public ActionResult<Booking> Add(int flightId, string passengerName)
        {
            var result = _bookingService.AddBooking(flightId, passengerName);
            return result == null ? BadRequest("Not enough seats or invalid flight.") : Ok(result);
        }

        [HttpPut("{id}")]
        public ActionResult<Booking> Update(int id, string passengerName)
        {
            var result = _bookingService.UpdateBooking(id, passengerName);
            return result == null ? NotFound("Booking not found.") : Ok(result);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            return _bookingService.DeleteBooking(id) ? NoContent() : NotFound();
        }
    }
}
