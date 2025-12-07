using Microsoft.EntityFrameworkCore;
using WebApplication12.Data;
using WebApplication12.Models;

namespace WebApplication12.Services
{
    public class BookingService : IBookingService
    {
        private readonly AppDbContext _db;
        private readonly IFlightService _flightService;

        public BookingService(AppDbContext db, IFlightService flightService)
        {
            _db = db;
            _flightService = flightService;
        }

        public IEnumerable<Booking> GetAllBookings()
        {
            return _db.Bookings.Include(b => b.Flight).ToList();
        }

        public Booking? AddBooking(int flightId, string passengerName)
        {
            if (!_flightService.ReduceSeat(flightId))
                return null;

            var booking = new Booking
            {
                FlightId = flightId,
                PassengerName = passengerName
            };

            _db.Bookings.Add(booking);
            _db.SaveChanges();
            return booking;
        }

        public Booking? UpdateBooking(int id, string passengerName)
        {
            var booking = _db.Bookings.FirstOrDefault(b => b.Id == id);
            if (booking == null) return null;

            booking.PassengerName = passengerName;
            _db.SaveChanges();
            return booking;
        }

        public bool DeleteBooking(int id)
        {
            var booking = _db.Bookings.FirstOrDefault(b => b.Id == id);
            if (booking == null) return false;

            _db.Bookings.Remove(booking);
            _db.SaveChanges();
            return true;
        }
    }
}
