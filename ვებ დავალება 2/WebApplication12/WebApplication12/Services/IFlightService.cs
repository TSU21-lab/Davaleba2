using WebApplication12.Models;

namespace WebApplication12.Services
{
    public interface IFlightService
    {
        IEnumerable<Flight> GetAllFlights();
        Flight? GetFlightById(int id);
        Flight AddFlight(Flight flight);
        Flight? UpdateFlight(int id, Flight updated);
        bool DeleteFlight(int id);
        bool ReduceSeat(int flightId);
    }
}
