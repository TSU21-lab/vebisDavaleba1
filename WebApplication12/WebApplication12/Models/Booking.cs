namespace WebApplication12.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int FlightId { get; set; }
        public string PassengerName { get; set; } = string.Empty;
        public DateTime BookingTime { get; set; } = DateTime.UtcNow;
    }
}
