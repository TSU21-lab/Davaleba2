using WebApplication12.Models;

namespace WebApplication12.Services
{
    public interface IBookingService
    {
        IEnumerable<Booking> GetAllBookings();
        Booking? AddBooking(int flightId, string passengerName);
        Booking? UpdateBooking(int id, string passengerName);
        bool DeleteBooking(int id);
    }
}
