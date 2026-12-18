using System.Collections.Generic;

namespace Cinex.API.Models
{
    public class BuyTicketModel
    {
        public decimal Amount { get; set; }

        public int CinemaUserId { get; set; }

        public int CinexUserID { get; set; }

        public int MovieScheduleListID { get; set; }

        public List<Seat> Seats { get; set; }

        public string SessionID { get; set; } = string.Empty;

        public decimal Surcharge { get; set; }

        public decimal UnitPrice { get; set; }

        public class Seat
        {
            public int SeatId { get; set; }

            public int PatronId { get; set; }

            public decimal Price { get; set; }
        }
    }
}
