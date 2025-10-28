using WebApplication12.Models;

namespace WebApplication12.Services
{
    public class BookingService : IBookingService
    {
        private readonly IFlightService _flightService;
        private readonly List<Booking> _bookings = new();

        public BookingService(IFlightService flightService)
        {
            _flightService = flightService;
        }

        public IEnumerable<Booking> GetAllBookings() => _bookings;

        public Booking? AddBooking(int flightId, string passengerName)
        {
            // Check seat availability
            if (!_flightService.ReduceSeat(flightId))
                return null;

            var booking = new Booking
            {
                Id = _bookings.Count + 1,
                FlightId = flightId,
                PassengerName = passengerName
            };

            _bookings.Add(booking);
            return booking;
        }
        public Booking? UpdateBooking(int id, string passengerName)
        {
            var booking = _bookings.FirstOrDefault(b => b.Id == id);
            if (booking == null) return null;

            booking.PassengerName = passengerName;
            return booking;
        }

        public bool DeleteBooking(int id)
        {
            var booking = _bookings.FirstOrDefault(b => b.Id == id);
            if (booking == null) return false;

            _bookings.Remove(booking);
            return true;
        }

    }
}
