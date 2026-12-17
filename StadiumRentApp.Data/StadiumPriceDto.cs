namespace StadiumRentApp.Data
{
    public class StadiumPriceDto
    {
        public int StadiumPriceId { get; set; }
        public int StadiumId { get; set; }
        public string StadiumName { get; set; }
        public int TimeSlotId { get; set; }
        public string SlotText { get; set; }
        public string PeriodLabel { get; set; }
        public decimal Price { get; set; }
    }
}
