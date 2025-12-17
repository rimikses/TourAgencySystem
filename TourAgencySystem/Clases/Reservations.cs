using System;

namespace TourAgencySystem
{
    public enum ReservationStatus
    {
        Pending = 1,
        Confirmed = 2,
        Cancelled = 3,
        Completed = 4
    }

    public class Reservation
    {
        public int Id { get; set; }
        public int TourId { get; set; }
        public int ClientId { get; set; }
        public DateTime ReservationDate { get; set; }
        public int PersonsCount { get; set; }
        public decimal TotalPrice { get; set; }
        public ReservationStatus Status { get; set; }
        public string Notes { get; set; }
        public int? WorkerId { get; set; } // Кто оформил

        public Reservation()
        {
            ReservationDate = DateTime.Now;
            Status = ReservationStatus.Pending;
        }
    }
}