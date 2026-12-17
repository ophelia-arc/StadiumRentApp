namespace StadiumRentApp.Data
{
    public class TimeSlot
    {
        public int TimeSlotId { get; set; }
        public string SlotText { get; set; }
        public int StartHour { get; set; }
        public decimal PriceMultiplier { get; set; }
        public string PeriodLabel { get; set; }
        public string DisplayText => $"{SlotText} ({PeriodLabel})";
    }
}
