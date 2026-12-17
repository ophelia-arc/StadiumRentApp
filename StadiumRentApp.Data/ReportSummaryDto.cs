namespace StadiumRentApp.Data
{
    public class ReportSummaryDto
    {
        public int TotalStadiums { get; set; }
        public int TotalBookings { get; set; }
        public int TodayBookings { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
