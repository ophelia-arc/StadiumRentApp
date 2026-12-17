using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace StadiumRentApp.Data
{
    public class StadiumRepository : IStadiumRepository
    {
        public List<Stadium> GetStadiums()
        {
            var list = new List<Stadium>();
            string sql = "SELECT StadiumId, Name, District, FieldType, BasePrice FROM Stadiums ORDER BY Name";
            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Stadium
                        {
                            StadiumId = Convert.ToInt32(r["StadiumId"]),
                            Name = r["Name"].ToString(),
                            District = r["District"].ToString(),
                            FieldType = r["FieldType"].ToString(),
                            BasePrice = Convert.ToDecimal(r["BasePrice"])
                        });
                    }
                }
            }
            return list;
        }

        public void AddStadium(Stadium s)
        {
            string insertStadium = @"INSERT INTO Stadiums (Name, District, FieldType, BasePrice)
                                     VALUES (@name, @district, @fieldType, @basePrice);
                                     SELECT SCOPE_IDENTITY();";

            string insertPrices = @"INSERT INTO StadiumPrices (StadiumId, TimeSlotId, Price)
                                    SELECT @sid, TimeSlotId, ROUND(@basePrice * PriceMultiplier, 0)
                                    FROM TimeSlots";

            using (var conn = Db.CreateConnection())
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    int newStadiumId;
                    using (var cmd = new SqlCommand(insertStadium, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@name", s.Name);
                        cmd.Parameters.AddWithValue("@district", s.District);
                        cmd.Parameters.AddWithValue("@fieldType", s.FieldType);
                        cmd.Parameters.AddWithValue("@basePrice", s.BasePrice);
                        newStadiumId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    using (var cmd2 = new SqlCommand(insertPrices, conn, tran))
                    {
                        cmd2.Parameters.AddWithValue("@sid", newStadiumId);
                        cmd2.Parameters.AddWithValue("@basePrice", s.BasePrice);
                        cmd2.ExecuteNonQuery();
                    }

                    tran.Commit();
                }
            }
        }

        public void UpdateStadium(Stadium s)
        {
            string sql = @"UPDATE Stadiums
                           SET Name = @name, District = @district, FieldType = @fieldType, BasePrice = @basePrice
                           WHERE StadiumId = @id";
            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", s.StadiumId);
                cmd.Parameters.AddWithValue("@name", s.Name);
                cmd.Parameters.AddWithValue("@district", s.District);
                cmd.Parameters.AddWithValue("@fieldType", s.FieldType);
                cmd.Parameters.AddWithValue("@basePrice", s.BasePrice);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteStadium(int stadiumId)
        {
            string sql = "DELETE FROM Stadiums WHERE StadiumId = @id";
            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", stadiumId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<TimeSlot> GetTimeSlots()
        {
            var list = new List<TimeSlot>();
            string sql = "SELECT TimeSlotId, SlotText, StartHour, PriceMultiplier, PeriodLabel FROM TimeSlots ORDER BY StartHour";
            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new TimeSlot
                        {
                            TimeSlotId = Convert.ToInt32(r["TimeSlotId"]),
                            SlotText = r["SlotText"].ToString(),
                            StartHour = Convert.ToInt32(r["StartHour"]),
                            PriceMultiplier = Convert.ToDecimal(r["PriceMultiplier"]),
                            PeriodLabel = r["PeriodLabel"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public decimal GetSlotPrice(int stadiumId, int timeSlotId)
        {
            string sql = "SELECT Price FROM StadiumPrices WHERE StadiumId = @sid AND TimeSlotId = @tid";
            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@sid", stadiumId);
                cmd.Parameters.AddWithValue("@tid", timeSlotId);
                conn.Open();
                object result = cmd.ExecuteScalar();
                return result == null || result == DBNull.Value ? 0 : Convert.ToDecimal(result);
            }
        }

        public List<StadiumPriceDto> GetPricesByStadium(int stadiumId)
        {
            var list = new List<StadiumPriceDto>();
            string sql = @"SELECT sp.StadiumPriceId, sp.StadiumId, s.Name AS StadiumName,
                                  sp.TimeSlotId, t.SlotText, t.PeriodLabel, sp.Price
                           FROM StadiumPrices sp
                           INNER JOIN Stadiums s ON sp.StadiumId = s.StadiumId
                           INNER JOIN TimeSlots t ON sp.TimeSlotId = t.TimeSlotId
                           WHERE sp.StadiumId = @sid
                           ORDER BY t.StartHour";
            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@sid", stadiumId);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new StadiumPriceDto
                        {
                            StadiumPriceId = Convert.ToInt32(r["StadiumPriceId"]),
                            StadiumId = Convert.ToInt32(r["StadiumId"]),
                            StadiumName = r["StadiumName"].ToString(),
                            TimeSlotId = Convert.ToInt32(r["TimeSlotId"]),
                            SlotText = r["SlotText"].ToString(),
                            PeriodLabel = r["PeriodLabel"].ToString(),
                            Price = Convert.ToDecimal(r["Price"])
                        });
                    }
                }
            }
            return list;
        }

        public void UpdateStadiumPrice(int stadiumPriceId, decimal newPrice)
        {
            string sql = "UPDATE StadiumPrices SET Price = @price WHERE StadiumPriceId = @id";
            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", stadiumPriceId);
                cmd.Parameters.AddWithValue("@price", newPrice);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Booking> GetBookings(string search = "")
        {
            var list = new List<Booking>();
            string sql = @"SELECT b.BookingId, b.StadiumId, s.Name AS StadiumName,
                                  b.TimeSlotId, t.SlotText AS TimeSlotText,
                                  b.CustomerName, b.CustomerPhone, b.BookingDate, b.TotalPrice
                           FROM Bookings b
                           INNER JOIN Stadiums s ON b.StadiumId = s.StadiumId
                           INNER JOIN TimeSlots t ON b.TimeSlotId = t.TimeSlotId
                           WHERE (@q = '' OR b.CustomerName LIKE '%' + @q + '%' OR s.Name LIKE '%' + @q + '%')
                           ORDER BY b.BookingDate DESC, t.StartHour ASC";
            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@q", search ?? "");
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Booking
                        {
                            BookingId = Convert.ToInt32(r["BookingId"]),
                            StadiumId = Convert.ToInt32(r["StadiumId"]),
                            StadiumName = r["StadiumName"].ToString(),
                            TimeSlotId = Convert.ToInt32(r["TimeSlotId"]),
                            TimeSlotText = r["TimeSlotText"].ToString(),
                            CustomerName = r["CustomerName"].ToString(),
                            CustomerPhone = r["CustomerPhone"].ToString(),
                            BookingDate = Convert.ToDateTime(r["BookingDate"]),
                            TotalPrice = Convert.ToDecimal(r["TotalPrice"])
                        });
                    }
                }
            }
            return list;
        }

        public bool IsSlotTaken(int stadiumId, DateTime bookingDate, int timeSlotId)
        {
            string sql = @"SELECT COUNT(*) FROM Bookings
                           WHERE StadiumId = @sid AND BookingDate = @dt AND TimeSlotId = @tid";
            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@sid", stadiumId);
                cmd.Parameters.AddWithValue("@dt", bookingDate.Date);
                cmd.Parameters.AddWithValue("@tid", timeSlotId);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public void AddBooking(Booking b)
        {
            string sql = @"INSERT INTO Bookings (CustomerName, CustomerPhone, BookingDate, TimeSlotId, TotalPrice, StadiumId)
                           VALUES (@name, @phone, @date, @tid, @price, @sid)";
            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@name", b.CustomerName);
                cmd.Parameters.AddWithValue("@phone", b.CustomerPhone);
                cmd.Parameters.AddWithValue("@date", b.BookingDate.Date);
                cmd.Parameters.AddWithValue("@tid", b.TimeSlotId);
                cmd.Parameters.AddWithValue("@price", b.TotalPrice);
                cmd.Parameters.AddWithValue("@sid", b.StadiumId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteBooking(int bookingId)
        {
            string sql = "DELETE FROM Bookings WHERE BookingId = @id";
            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", bookingId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public ReportSummaryDto GetReportSummary()
        {
            var dto = new ReportSummaryDto();
            string sql = @"
                SELECT
                    (SELECT COUNT(*) FROM Stadiums) AS TotalStadiums,
                    (SELECT COUNT(*) FROM Bookings) AS TotalBookings,
                    (SELECT COUNT(*) FROM Bookings WHERE BookingDate = CAST(GETDATE() AS DATE)) AS TodayBookings,
                    (SELECT ISNULL(SUM(TotalPrice), 0) FROM Bookings) AS TotalRevenue";
            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        dto.TotalStadiums = Convert.ToInt32(r["TotalStadiums"]);
                        dto.TotalBookings = Convert.ToInt32(r["TotalBookings"]);
                        dto.TodayBookings = Convert.ToInt32(r["TodayBookings"]);
                        dto.TotalRevenue = Convert.ToDecimal(r["TotalRevenue"]);
                    }
                }
            }
            return dto;
        }

        public List<MonthlyRevenueDto> GetMonthlyRevenue()
        {
            var list = new List<MonthlyRevenueDto>();
            string sql = @"
                SELECT FORMAT(BookingDate, 'yyyy-MM') AS MonthLabel, SUM(TotalPrice) AS Revenue
                FROM Bookings
                GROUP BY FORMAT(BookingDate, 'yyyy-MM')
                ORDER BY MonthLabel ASC";
            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new MonthlyRevenueDto
                        {
                            MonthLabel = r["MonthLabel"].ToString(),
                            Revenue = Convert.ToDecimal(r["Revenue"])
                        });
                    }
                }
            }
            return list;
        }

        public List<StadiumRevenueDto> GetRevenueByStadium()
        {
            var list = new List<StadiumRevenueDto>();
            string sql = @"
                SELECT s.Name AS StadiumName, ISNULL(SUM(b.TotalPrice), 0) AS Revenue
                FROM Stadiums s
                LEFT JOIN Bookings b ON s.StadiumId = b.StadiumId
                GROUP BY s.Name
                ORDER BY Revenue DESC";
            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new StadiumRevenueDto
                        {
                            StadiumName = r["StadiumName"].ToString(),
                            Revenue = Convert.ToDecimal(r["Revenue"])
                        });
                    }
                }
            }
            return list;
        }
    }
}
