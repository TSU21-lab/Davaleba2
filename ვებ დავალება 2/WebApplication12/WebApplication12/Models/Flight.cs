namespace WebApplication12.Models
{
    public class Flight
    {
        public int Id { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public DateTime DepartureTime { get; set; }
        public int AvailableSeats { get; set; }

        public List<Booking> Bookings { get; set; }
    }
}
