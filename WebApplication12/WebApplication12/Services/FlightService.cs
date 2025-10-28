using WebApplication12.Models;
namespace WebApplication12.Services
{
    public class FlightService : IFlightService
    {
        private readonly List<Flight> _flights = new();

        public FlightService()
        {
            // Seed some sample data
            _flights.Add(new Flight { Id = 1, From = "Tbilisi", To = "Paris", DepartureTime = DateTime.Now.AddHours(5), AvailableSeats = 3 });
            _flights.Add(new Flight { Id = 2, From = "Berlin", To = "London", DepartureTime = DateTime.Now.AddHours(2), AvailableSeats = 5 });
        }

        public IEnumerable<Flight> GetAllFlights() => _flights;

        public Flight? GetFlightById(int id) => _flights.FirstOrDefault(f => f.Id == id);

        public Flight AddFlight(Flight flight)
        {
            flight.Id = _flights.Count + 1;
            _flights.Add(flight);
            return flight;
        }

        public bool ReduceSeat(int flightId)
        {
            var flight = GetFlightById(flightId);
            if (flight == null || flight.AvailableSeats <= 0) return false;

            flight.AvailableSeats--;
            return true;
        }
        public Flight? UpdateFlight(int id, Flight updated)
        {
            var flight = GetFlightById(id);
            if (flight == null) return null;

            flight.From = updated.From;
            flight.To = updated.To;
            flight.DepartureTime = updated.DepartureTime;
            flight.AvailableSeats = updated.AvailableSeats;
            return flight;
        }

        public bool DeleteFlight(int id)
        {
            var flight = GetFlightById(id);
            if (flight == null) return false;

            _flights.Remove(flight);
            return true;
        }
        

    }
}
