using Cinex.API.Models;
using Cinex.API.Services.Interfaces;
using Cinex.Core.Entities;
using Cinex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Cinex.API.Services
{
    public class ReservationRepository : IReservationRepository
    {
        private readonly CinexContext _context;

        public ReservationRepository(CinexContext context)
        {
            _context = context;
        }
        
        public async Task<bool> CheckIfTheSeatIsAvailable(int modelScheduleListID, List<int> seatIds)
        {
            bool isSuccess = false;
            var existingReservations = await _context.Set<MovieScheduleListReserveSeat>()
       .AnyAsync(x => x.MovieScheduleListId == modelScheduleListID
                   && seatIds.Contains(x.CinemaSeatId)
                   && x.Status == 1);

            if (existingReservations)
            {
                return false;
            }
            return true;
        }
        public async Task<bool> CreateReservation(BuyTicketModel model)
        {
            bool isSuccess = false;
            if (model.Seats == null || model.Seats.Count == 0)
            {
                return false;
            }
            var seatIds = model.Seats.Select(x => x.SeatId).ToList();
            var isAvailable = await this.CheckIfTheSeatIsAvailable(model.MovieScheduleListID, seatIds);
            if (!isAvailable)
            {
                return false;
            }
            var latestRsveseat = _context.Set<MovieScheduleListReserveSeat>().OrderByDescending(x => x.Id).FirstOrDefault();
            var latestOR = latestRsveseat.ORNumber;
            long.TryParse(latestOR, out long orCounter);

           
            var seatSurcharges = SplitAmount(model.Surcharge, model.Seats.Count);

            var ticket = new Ticket
            {
                UserId = model.CinexUserID,
                SessionId = model.SessionID,
                DateTime = System.DateTime.Now,
                Status = 1,
                Terminal= "DVO-CNM-TCK-01",
                MovieScheduleListId = model.MovieScheduleListID,

                // Use a multi-line statement block inside Select to safely increment the number
                MovieScheduleListReserveSeats = model.Seats.Select((seat, index) =>
                {
                    orCounter++; // Move to the next sequence number

                    return new MovieScheduleListReserveSeat
                    {
                        MovieScheduleListId = model.MovieScheduleListID,
                        CinemaSeatId = seat.SeatId,
                        PatronId = seat.PatronId,
                        Price = seat.Price,
                        SurchargePrice = seatSurcharges[index],
                        OrdinancePrice = 0,
                        Status = 1,
                        AmusementTaxAmount = 0,
                        CulturalTaxAmount = 0,
                        VatAmount = 0,
                        BasePrice = seat.Price,
                        ORNumber = orCounter.ToString("D9") // Generates padded string (e.g., "000265998")
                    };
                }).ToList()
            };

            _context.Set<Ticket>().Add(ticket);
            var affected = await _context.SaveChangesAsync();
            return true;
        }

        // Splits a total into per-seat amounts rounded to centavos; the last seat takes any
        // rounding difference so the seats always add up to the total.
        private static decimal[] SplitAmount(decimal total, int count)
        {
            var share = Math.Round(total / count, 2);
            var amounts = Enumerable.Repeat(share, count).ToArray();
            amounts[count - 1] = total - share * (count - 1);
            return amounts;
        }
    }
}
