using Microsoft.AspNetCore.Mvc;
using WebApplication12.Models;
using WebApplication12.Services;

namespace WebApplication12.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FlightsController : ControllerBase
    {
        private readonly IFlightService _flightService;

        public FlightsController(IFlightService flightService)
        {
            _flightService = flightService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Flight>> GetAll() =>
            Ok(_flightService.GetAllFlights());

        [HttpGet("{id}")]
        public ActionResult<Flight> Get(int id)
        {
            var result = _flightService.GetFlightById(id);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpPost]
        public ActionResult<Flight> Add(Flight flight)
        {
            var added = _flightService.AddFlight(flight);
            return CreatedAtAction(nameof(Get), new { id = added.Id }, added);
        }

        [HttpPut("{id}")]
        public ActionResult<Flight> Update(int id, Flight updated)
        {
            var result = _flightService.UpdateFlight(id, updated);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            return _flightService.DeleteFlight(id) ? NoContent() : NotFound();
        }
    }
}
