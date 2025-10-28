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
        public ActionResult<IEnumerable<Booking>> GetAll() => Ok(_bookingService.GetAllBookings());

        [HttpPost]
        public ActionResult<Booking> Book(int flightId, string passengerName)
        {
            var booking = _bookingService.AddBooking(flightId, passengerName);
            if (booking is null)
                return BadRequest("Flight not found or no available seats.");

            return Ok(booking);
        }
        [HttpPut("{id}")]
        public ActionResult<Booking> Update(int id, string passengerName)
        {
            var booking = _bookingService.UpdateBooking(id, passengerName);
            if (booking == null)
                return NotFound("Booking not found.");

            return Ok(booking);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            bool deleted = _bookingService.DeleteBooking(id);
            if (!deleted)
                return NotFound("Booking not found.");

            return NoContent();
        }

    }
}
