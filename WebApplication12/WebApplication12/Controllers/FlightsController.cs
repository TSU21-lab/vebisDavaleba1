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
        public ActionResult<IEnumerable<Flight>> GetAll() => Ok(_flightService.GetAllFlights());

        [HttpGet("{id}")]
        public ActionResult<Flight> Get(int id)
        {
            var flight = _flightService.GetFlightById(id);
            return flight is null ? NotFound() : Ok(flight);
        }

        [HttpPost]
        public ActionResult<Flight> Add(Flight flight)
        {
            var added = _flightService.AddFlight(flight);
            return CreatedAtAction(nameof(Get), new { id = added.Id }, added);
        }
        
        [HttpPut("{id}")]
        public ActionResult<Flight> Update(int id, Flight updatedFlight)
        {
            var flight = _flightService.UpdateFlight(id, updatedFlight);
            if (flight == null)
            return NotFound("Flight not found.");

        return Ok(flight);
        }   

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            bool deleted = _flightService.DeleteFlight(id);
            if (!deleted)
            return NotFound("Flight not found.");

            return NoContent();
        }
        

    }
    
}
