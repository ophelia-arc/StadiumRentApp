USE master;
GO
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'StadiumDB')
BEGIN
    ALTER DATABASE StadiumDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE StadiumDB;
END
GO

CREATE DATABASE StadiumDB;
GO
USE StadiumDB;
GO

-- 1. Stadionlar cədvəli
CREATE TABLE Stadiums (
    StadiumId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL UNIQUE,
    District NVARCHAR(60) NOT NULL,
    FieldType NVARCHAR(50) NOT NULL, -- Örtülü (Qapalı) / Açıq Hava
    BasePrice DECIMAL(10, 2) NOT NULL CHECK (BasePrice > 0)
);
GO

-- 2. Standart saat intervalları və vaxta görə tarif əmsalı (gündüz ucuz, axşam baha)
CREATE TABLE TimeSlots (
    TimeSlotId INT IDENTITY(1,1) PRIMARY KEY,
    SlotText NVARCHAR(30) NOT NULL UNIQUE,
    StartHour INT NOT NULL CHECK (StartHour BETWEEN 0 AND 23),
    PriceMultiplier DECIMAL(5, 2) NOT NULL CHECK (PriceMultiplier > 0),
    PeriodLabel NVARCHAR(30) NOT NULL -- Səhər / Gündüz / Axşamüstü / Axşam / Gecə
);
GO

-- 3. Stadionların konkret saat üzrə standart qiymətləri
CREATE TABLE StadiumPrices (
    StadiumPriceId INT IDENTITY(1,1) PRIMARY KEY,
    StadiumId INT NOT NULL,
    TimeSlotId INT NOT NULL,
    Price DECIMAL(10, 2) NOT NULL CHECK (Price > 0),
    CONSTRAINT FK_StadiumPrices_Stadiums FOREIGN KEY (StadiumId) REFERENCES Stadiums(StadiumId) ON DELETE CASCADE,
    CONSTRAINT FK_StadiumPrices_TimeSlots FOREIGN KEY (TimeSlotId) REFERENCES TimeSlots(TimeSlotId) ON DELETE CASCADE,
    CONSTRAINT UQ_Stadium_TimeSlot UNIQUE (StadiumId, TimeSlotId)
);
GO

-- 4. Bronlar (Kirayələr) cədvəli
CREATE TABLE Bookings (
    BookingId INT IDENTITY(1,1) PRIMARY KEY,
    CustomerName NVARCHAR(100) NOT NULL,
    CustomerPhone NVARCHAR(30) NOT NULL,
    BookingDate DATE NOT NULL,
    TimeSlotId INT NOT NULL,
    TotalPrice DECIMAL(10, 2) NOT NULL CHECK (TotalPrice > 0),
    StadiumId INT NOT NULL,
    CONSTRAINT FK_Bookings_Stadiums FOREIGN KEY (StadiumId) REFERENCES Stadiums(StadiumId),
    CONSTRAINT FK_Bookings_TimeSlots FOREIGN KEY (TimeSlotId) REFERENCES TimeSlots(TimeSlotId)
);
GO

-- İlkin məlumatlar: Stadionlar
INSERT INTO Stadiums (Name, District, FieldType, BasePrice) VALUES
(N'Gənclik Olimpik Arena', N'Gənclik', N'Örtülü (Qapalı)', 70.00),
(N'Nərimanov Pro Pitch', N'Nərimanov', N'Açıq Hava', 50.00),
(N'Yasamal Champions Dome', N'Yasamal', N'Örtülü (Qapalı)', 85.00),
(N'Xətai Sahil Meydançası', N'Xətai', N'Açıq Hava', 60.00),
(N'Binəqədi Goal Center', N'Binəqədi', N'Örtülü (Qapalı)', 45.00);
GO

-- İlkin məlumatlar: Saat intervalları (Pik sözü yoxdur)
INSERT INTO TimeSlots (SlotText, StartHour, PriceMultiplier, PeriodLabel) VALUES
(N'09:00 - 10:00', 9,  0.80, N'Səhər'),
(N'10:00 - 11:00', 10, 0.80, N'Səhər'),
(N'11:00 - 12:00', 11, 0.80, N'Səhər'),
(N'12:00 - 13:00', 12, 0.90, N'Gündüz'),
(N'13:00 - 14:00', 13, 0.90, N'Gündüz'),
(N'14:00 - 15:00', 14, 0.90, N'Gündüz'),
(N'15:00 - 16:00', 15, 0.90, N'Gündüz'),
(N'16:00 - 17:00', 16, 1.00, N'Axşamüstü'),
(N'17:00 - 18:00', 17, 1.00, N'Axşamüstü'),
(N'18:00 - 19:00', 18, 1.20, N'Axşam'),
(N'19:00 - 20:00', 19, 1.30, N'Axşam'),
(N'20:00 - 21:00', 20, 1.30, N'Axşam'),
(N'21:00 - 22:00', 21, 1.30, N'Axşam'),
(N'22:00 - 23:00', 22, 1.15, N'Gecə');
GO

-- Hər stadion üçün hər saat intervalının standart qiymətinin avtomatik doldurulması
INSERT INTO StadiumPrices (StadiumId, TimeSlotId, Price)
SELECT s.StadiumId, t.TimeSlotId, ROUND(s.BasePrice * t.PriceMultiplier, 0)
FROM Stadiums s
CROSS JOIN TimeSlots t;
GO

-- Keçən aylara aid tarixi bronlar (Hesabat Dashboard qrafikləri üçün)
INSERT INTO Bookings (CustomerName, CustomerPhone, BookingDate, TimeSlotId, TotalPrice, StadiumId)
SELECT v.CustomerName, v.CustomerPhone, v.BookingDate, t.TimeSlotId, sp.Price, s.StadiumId
FROM (VALUES
    (N'Kamran Həsənov',  N'050-211-11-22', DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 12)), N'19:00 - 20:00', N'Gənclik Olimpik Arena'),
    (N'Tural Əliyev',    N'055-322-44-55', DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 18)), N'14:00 - 15:00', N'Nərimanov Pro Pitch'),
    (N'Orxan Məmmədli',  N'070-433-66-77', DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 5)),  N'20:00 - 21:00', N'Yasamal Champions Dome'),
    (N'Vüsal Quliyev',   N'051-544-77-88', DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 14)), N'18:00 - 19:00', N'Gənclik Olimpik Arena'),
    (N'Samir Babayev',   N'050-655-88-99', DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 22)), N'10:00 - 11:00', N'Binəqədi Goal Center'),
    (N'Elnur Rzayev',    N'055-766-99-00', DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 7)),  N'21:00 - 22:00', N'Yasamal Champions Dome'),
    (N'Namiq Kərimov',   N'077-877-11-33', DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 15)), N'16:00 - 17:00', N'Xətai Sahil Meydançası'),
    (N'Fərid İsmayılov', N'050-988-22-44', DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 21)), N'19:00 - 20:00', N'Nərimanov Pro Pitch'),
    (N'Murad Hüseynov',  N'055-199-33-55', DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 4)),  N'20:00 - 21:00', N'Gənclik Olimpik Arena'),
    (N'Anar Nəsirov',    N'070-200-44-66', DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 11)), N'17:00 - 18:00', N'Xətai Sahil Meydançası'),
    (N'Zaur Vəliyev',    N'051-311-55-77', DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 19)), N'21:00 - 22:00', N'Yasamal Champions Dome'),
    (N'Cavid Əhmədov',   N'050-422-66-88', DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 25)), N'13:00 - 14:00', N'Binəqədi Goal Center'),
    (N'Rəşad Əliyev',    N'050-555-12-34', CAST(GETDATE() AS DATE), N'20:00 - 21:00', N'Gənclik Olimpik Arena'),
    (N'Elvin Məmmədov',  N'055-444-98-76', CAST(GETDATE() AS DATE), N'21:00 - 22:00', N'Nərimanov Pro Pitch')
) AS v(CustomerName, CustomerPhone, BookingDate, SlotText, StadiumName)
INNER JOIN Stadiums s ON s.Name = v.StadiumName
INNER JOIN TimeSlots t ON t.SlotText = v.SlotText
INNER JOIN StadiumPrices sp ON sp.StadiumId = s.StadiumId AND sp.TimeSlotId = t.TimeSlotId;
GO
