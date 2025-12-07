using Microsoft.EntityFrameworkCore;
using WebApplication12.Data;
using WebApplication12.Models;

namespace WebApplication12.Services
{
    public class FlightService : IFlightService
    {
        private readonly AppDbContext _db;

        public FlightService(AppDbContext db)
        {
            _db = db;
        }

        public IEnumerable<Flight> GetAllFlights()
        {
            return _db.Flights.Include(f => f.Bookings).ToList();
        }

        public Flight? GetFlightById(int id)
        {
            return _db.Flights.Include(f => f.Bookings).FirstOrDefault(f => f.Id == id);
        }

        public Flight AddFlight(Flight flight)
        {
            _db.Flights.Add(flight);
            _db.SaveChanges();
            return flight;
        }

        public bool ReduceSeat(int flightId)
        {
            var flight = _db.Flights.FirstOrDefault(f => f.Id == flightId);
            if (flight == null || flight.AvailableSeats <= 0)
                return false;

            flight.AvailableSeats--;
            _db.SaveChanges();
            return true;
        }

        public Flight? UpdateFlight(int id, Flight updatedFlight)
        {
            var flight = _db.Flights.FirstOrDefault(f => f.Id == id);
            if (flight == null) return null;

            flight.From = updatedFlight.From;
            flight.To = updatedFlight.To;
            flight.DepartureTime = updatedFlight.DepartureTime;
            flight.AvailableSeats = updatedFlight.AvailableSeats;

            _db.SaveChanges();
            return flight;
        }

        public bool DeleteFlight(int id)
        {
            var flight = _db.Flights.FirstOrDefault(f => f.Id == id);
            if (flight == null) return false;

            _db.Flights.Remove(flight);
            _db.SaveChanges();
            return true;
        }
    }
}
