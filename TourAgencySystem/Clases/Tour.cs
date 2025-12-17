using System;

namespace TourAgencySystem
{
    public class Tour
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Price { get; set; }
        public int AvailablePlaces { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }

        public Tour()
        {
            CreatedDate = DateTime.Now;
            IsActive = true;
        }
    }
}