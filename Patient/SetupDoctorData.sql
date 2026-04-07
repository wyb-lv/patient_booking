-- ============================================
-- Setup Doctor Data
-- Recreate DoctorSchedules and TimeSlots with IDENTITY
-- Insert data into Doctors, DoctorSchedules, TimeSlots
-- ============================================

USE VMedDB;
GO

PRINT '========================================';
PRINT 'Setting Up Doctor Data';
PRINT '========================================';
PRINT '';

-- ============================================
-- STEP 1: Drop Foreign Keys
-- ============================================
PRINT 'Step 1: Dropping foreign key constraints...';

-- Drop FK from Appointments to TimeSlots (must drop first)
IF OBJECT_ID('FK_Appointments_TimeSlots', 'F') IS NOT NULL
    ALTER TABLE Appointments DROP CONSTRAINT FK_Appointments_TimeSlots;

-- Drop FK from TimeSlots to Doctors
IF OBJECT_ID('FK_TimeSlots_Doctors', 'F') IS NOT NULL
    ALTER TABLE TimeSlots DROP CONSTRAINT FK_TimeSlots_Doctors;

-- Drop FK from DoctorSchedules to Doctors
IF OBJECT_ID('FK_DoctorSchedules_Doctors', 'F') IS NOT NULL
    ALTER TABLE DoctorSchedules DROP CONSTRAINT FK_DoctorSchedules_Doctors;

-- Drop FK from Appointments to Doctors
IF OBJECT_ID('FK_Appointments_Doctors', 'F') IS NOT NULL
    ALTER TABLE Appointments DROP CONSTRAINT FK_Appointments_Doctors;

PRINT '  ✓ Foreign keys dropped';
PRINT '';

-- ============================================
-- STEP 2: Recreate DoctorSchedules with IDENTITY
-- ============================================
PRINT 'Step 2: Recreating DoctorSchedules table with IDENTITY...';

DROP TABLE IF EXISTS DoctorSchedules;

CREATE TABLE DoctorSchedules (
    ScheduleId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    DoctorId INT NOT NULL,
    DayOfWeek INT NOT NULL,
    StartTime TIME NOT NULL,
    EndTime TIME NOT NULL,
    SlotDurationMinutes INT DEFAULT 30,
    IsClosed BIT DEFAULT 0
);

PRINT '  ✓ DoctorSchedules table recreated with IDENTITY';
PRINT '';

-- ============================================
-- STEP 3: Recreate TimeSlots with IDENTITY
-- ============================================
PRINT 'Step 3: Recreating TimeSlots table with IDENTITY...';

DROP TABLE IF EXISTS TimeSlots;

CREATE TABLE TimeSlots (
    TimeSlotId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    DoctorId INT NOT NULL,
    SlotDate DATE NOT NULL,
    StartTime TIME NOT NULL,
    EndTime TIME NOT NULL,
    IsBooked BIT DEFAULT 0,
    IsBlocked BIT DEFAULT 0
);

PRINT '  ✓ TimeSlots table recreated with IDENTITY';
PRINT '';

-- ============================================
-- STEP 4: Recreate Foreign Keys
-- ============================================
PRINT 'Step 4: Recreating foreign key constraints...';

ALTER TABLE DoctorSchedules
    ADD CONSTRAINT FK_DoctorSchedules_Doctors
    FOREIGN KEY (DoctorId) REFERENCES Doctors(DoctorId);

ALTER TABLE TimeSlots
    ADD CONSTRAINT FK_TimeSlots_Doctors
    FOREIGN KEY (DoctorId) REFERENCES Doctors(DoctorId);

ALTER TABLE Appointments
    ADD CONSTRAINT FK_Appointments_Doctors
    FOREIGN KEY (DoctorId) REFERENCES Doctors(DoctorId);

ALTER TABLE Appointments
    ADD CONSTRAINT FK_Appointments_TimeSlots
    FOREIGN KEY (TimeSlotId) REFERENCES TimeSlots(TimeSlotId);

PRINT '  ✓ Foreign keys recreated';
PRINT '';

-- ============================================
-- STEP 5: Insert Doctors (Manual DoctorId)
-- ============================================
PRINT 'Step 5: Inserting Doctors...';

INSERT INTO Doctors (DoctorId, UserId, SpecialtyId, FirstName, LastName, Email, PhoneNumber, Qualification, YearsOfExperience, Description, ProfileImageUrl, IsAvailable, IsActive, CreatedAt) 
VALUES
(1, 'd1000000-0000-0000-0000-000000000001', 1, N'Nguyễn Văn', N'Minh', 'dr.nguyenvanminh@vmed.com', '0901234567', 
 N'Bác sĩ Nội khoa, Bệnh viện Chợ Rẫy', 10, 
 N'Chuyên điều trị các bệnh về tiêu hóa, gan mật.',
 '/images/doctors/doctor1.jpg', 1, 1, GETDATE()),
(2, 'd2000000-0000-0000-0000-000000000002', 2, N'Trần Thị', N'Hương', 'dr.tranthihuong@vmed.com', '0902345678', 
 N'Bác sĩ Nhi khoa, Bệnh viện Nhi Đồng 1', 8,
 N'Chuyên khám và điều trị bệnh cho trẻ em.', 
 '/images/doctors/doctor2.jpg', 1, 1, GETDATE()),
(3, 'd3000000-0000-0000-0000-000000000003', 3, N'Lê Quang', N'Dũng', 'dr.lequangdung@vmed.com', '0903456789', 
 N'Bác sĩ Tim mạch, Viện Tim TPHCM', 15,
 N'Chuyên điều trị bệnh tim mạch, cao huyết áp.', 
 '/images/doctors/doctor3.jpg', 1, 1, GETDATE());

PRINT '  ✓ Inserted ' + CAST(@@ROWCOUNT AS VARCHAR) + ' doctors';
PRINT '';

-- ============================================
-- STEP 6: Insert Doctor Schedules (Auto ScheduleId)
-- ============================================
PRINT 'Step 6: Inserting Doctor Schedules...';

INSERT INTO DoctorSchedules (DoctorId, DayOfWeek, StartTime, EndTime, SlotDurationMinutes, IsClosed)
VALUES
-- Dr. Nguyễn Văn Minh (DoctorId=1) - Monday to Friday
(1, 1, '08:00:00', '12:00:00', 30, 0),  (1, 1, '14:00:00', '17:00:00', 30, 0),
(1, 2, '08:00:00', '12:00:00', 30, 0),  (1, 2, '14:00:00', '17:00:00', 30, 0),
(1, 3, '08:00:00', '12:00:00', 30, 0),  (1, 3, '14:00:00', '17:00:00', 30, 0),
(1, 4, '08:00:00', '12:00:00', 30, 0),  (1, 4, '14:00:00', '17:00:00', 30, 0),
(1, 5, '08:00:00', '12:00:00', 30, 0),  (1, 5, '14:00:00', '17:00:00', 30, 0),

-- Dr. Trần Thị Hương (DoctorId=2) - Monday to Saturday
(2, 1, '08:00:00', '12:00:00', 30, 0),  (2, 1, '13:00:00', '17:00:00', 30, 0),
(2, 2, '08:00:00', '12:00:00', 30, 0),  (2, 2, '13:00:00', '17:00:00', 30, 0),
(2, 3, '08:00:00', '12:00:00', 30, 0),  (2, 3, '13:00:00', '17:00:00', 30, 0),
(2, 4, '08:00:00', '12:00:00', 30, 0),  (2, 4, '13:00:00', '17:00:00', 30, 0),
(2, 5, '08:00:00', '12:00:00', 30, 0),  (2, 5, '13:00:00', '17:00:00', 30, 0),
(2, 6, '08:00:00', '12:00:00', 30, 0),

-- Dr. Lê Quang Dũng (DoctorId=3) - Monday to Friday
(3, 1, '09:00:00', '12:00:00', 30, 0),  (3, 1, '14:00:00', '18:00:00', 30, 0),
(3, 2, '09:00:00', '12:00:00', 30, 0),  (3, 2, '14:00:00', '18:00:00', 30, 0),
(3, 3, '09:00:00', '12:00:00', 30, 0),  (3, 3, '14:00:00', '18:00:00', 30, 0),
(3, 4, '09:00:00', '12:00:00', 30, 0),  (3, 4, '14:00:00', '18:00:00', 30, 0),
(3, 5, '09:00:00', '12:00:00', 30, 0),  (3, 5, '14:00:00', '18:00:00', 30, 0);

PRINT '  ✓ Inserted ' + CAST(@@ROWCOUNT AS VARCHAR) + ' doctor schedules';
PRINT '';

-- ============================================
-- STEP 7: Generate Time Slots (Auto TimeSlotId)
-- ============================================
PRINT 'Step 7: Generating Time Slots for next 30 days...';

DECLARE @StartDate DATE = CAST(GETDATE() AS DATE);
DECLARE @EndDate DATE = DATEADD(DAY, 30, @StartDate);
DECLARE @CurrentDate DATE = @StartDate;
DECLARE @DayOfWeek INT;
DECLARE @TimeSlotCount INT = 0;

WHILE @CurrentDate <= @EndDate
BEGIN
    SET @DayOfWeek = DATEPART(WEEKDAY, @CurrentDate);

    INSERT INTO TimeSlots (DoctorId, SlotDate, StartTime, EndTime, IsBooked, IsBlocked)
    SELECT
        ds.DoctorId,
        @CurrentDate,
        CAST(DATEADD(MINUTE, n.Number * ds.SlotDurationMinutes,
            CAST(@CurrentDate AS DATETIME) + CAST(ds.StartTime AS DATETIME)) AS TIME),
        CAST(DATEADD(MINUTE, (n.Number + 1) * ds.SlotDurationMinutes,
            CAST(@CurrentDate AS DATETIME) + CAST(ds.StartTime AS DATETIME)) AS TIME),
        0, 0
    FROM DoctorSchedules ds
    CROSS JOIN (
        SELECT 0 AS Number UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL
        SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL
        SELECT 8 UNION ALL SELECT 9 UNION ALL SELECT 10 UNION ALL SELECT 11 UNION ALL
        SELECT 12 UNION ALL SELECT 13 UNION ALL SELECT 14 UNION ALL SELECT 15
    ) n
    WHERE ds.DayOfWeek = @DayOfWeek
      AND ds.IsClosed = 0
      AND DATEADD(MINUTE, (n.Number + 1) * ds.SlotDurationMinutes,
          CAST(ds.StartTime AS DATETIME)) <= CAST(ds.EndTime AS DATETIME);

    SET @TimeSlotCount = @TimeSlotCount + @@ROWCOUNT;
    SET @CurrentDate = DATEADD(DAY, 1, @CurrentDate);
END

PRINT '  ✓ Generated ' + CAST(@TimeSlotCount AS VARCHAR) + ' time slots';
PRINT '';

-- ============================================
-- VERIFICATION
-- ============================================
PRINT '========================================';
PRINT 'VERIFICATION';
PRINT '========================================';
PRINT '';

SELECT 'Doctors' AS TableName, COUNT(*) AS RecordCount FROM Doctors
UNION ALL
SELECT 'DoctorSchedules', COUNT(*) FROM DoctorSchedules
UNION ALL
SELECT 'TimeSlots', COUNT(*) FROM TimeSlots;

PRINT '';
PRINT '========================================';
PRINT '✓ SETUP COMPLETED SUCCESSFULLY!';
PRINT '========================================';
PRINT '';
PRINT 'Summary:';
PRINT '  - Doctors: 3 records (manual DoctorId: 1, 2, 3)';
PRINT '  - DoctorSchedules: 31 records (auto ScheduleId)';
PRINT '  - TimeSlots: Generated for 30 days (auto TimeSlotId)';
PRINT '';
PRINT 'Login Credentials:';
PRINT '  - dr.nguyenvanminh@vmed.com / 123456';
PRINT '  - dr.tranthihuong@vmed.com / 123456';
PRINT '  - dr.lequangdung@vmed.com / 123456';
PRINT '';
PRINT 'Doctors will be redirected to /Doctor/Doctor/Index after login!';
PRINT '';

GO

