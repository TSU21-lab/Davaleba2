namespace WebApplication12.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public string PassengerName { get; set; }

        public int FlightId { get; set; }
        public Flight Flight { get; set; }
    }
}
