namespace WebApplication12.Models
{
    public class Flight
    {
        public int Id { get; set; }
        public string From { get; set; } = string.Empty;
        public string To { get; set; } = string.Empty;
        public DateTime DepartureTime { get; set; }
        public int AvailableSeats { get; set; }
    }
}
