using System;

namespace StadiumRentApp.Data
{
    public class Booking
    {
        public int BookingId { get; set; }
        public int StadiumId { get; set; }
        public string StadiumName { get; set; }
        public int TimeSlotId { get; set; }
        public string TimeSlotText { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public DateTime BookingDate { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
