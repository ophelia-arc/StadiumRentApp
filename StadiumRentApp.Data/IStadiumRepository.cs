using System;
using System.Collections.Generic;

namespace StadiumRentApp.Data
{
    public interface IStadiumRepository
    {
        List<Stadium> GetStadiums();
        void AddStadium(Stadium s);
        void UpdateStadium(Stadium s);
        void DeleteStadium(int stadiumId);

        List<TimeSlot> GetTimeSlots();
        decimal GetSlotPrice(int stadiumId, int timeSlotId);
        List<StadiumPriceDto> GetPricesByStadium(int stadiumId);
        void UpdateStadiumPrice(int stadiumPriceId, decimal newPrice);

        List<Booking> GetBookings(string search = "");
        bool IsSlotTaken(int stadiumId, DateTime bookingDate, int timeSlotId);
        void AddBooking(Booking b);
        void DeleteBooking(int bookingId);

        ReportSummaryDto GetReportSummary();
        List<MonthlyRevenueDto> GetMonthlyRevenue();
        List<StadiumRevenueDto> GetRevenueByStadium();
    }
}
