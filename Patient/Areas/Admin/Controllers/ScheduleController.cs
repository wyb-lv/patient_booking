using Patient.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Patient.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Administrator")]
    public class ScheduleController : Controller
    {
        private readonly VmedDbContext _context;

        public ScheduleController(VmedDbContext context)
        {
            _context = context;
        }

        // ================= SEARCH =================
        [HttpGet]
        public IActionResult Index(string doctorName, DateTime? scheduledate)
        {
            var query = _context.DoctorSchedules
                                .Include(s => s.Doctor)
                                .AsQueryable();

            if (!string.IsNullOrEmpty(doctorName))
            {
                query = query.Where(s => s.Doctor.FirstName.Contains(doctorName) ||
                                         s.Doctor.LastName.Contains(doctorName));
            }

            if (scheduledate.HasValue)
            {
                int dayOfWeek = (int)scheduledate.Value.DayOfWeek;
                query = query.Where(s => s.DayOfWeek == dayOfWeek);
            }

            ViewBag.Doctors = _context.Doctors.ToList();
            return View(query.ToList());
        }

        // ================= ADD =================
        [HttpGet]
        public IActionResult AddSchedule()
        {
            ViewBag.Doctors = _context.Doctors.ToList();
            ViewBag.TimeSlots = new[]
            {
                "08:00","09:00","10:00","11:00","13:00","14:00","15:00","16:00"
            }.ToList();

            return View(new DoctorSchedule());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddSchedule(int DoctorId, int DayOfWeek, string StartTime, string EndTime, int SlotDurationMinutes, bool IsClosed = false)
        {
            // Kiểm tra giá trị bắt buộc
            if (!TimeSpan.TryParse(StartTime, out TimeSpan start))
                ModelState.AddModelError("StartTime", "Invalid Start Time");

            if (!TimeSpan.TryParse(EndTime, out TimeSpan end))
                ModelState.AddModelError("EndTime", "Invalid End Time");

            if (!ModelState.IsValid)
            {
                ViewBag.Doctors = _context.Doctors.ToList();
                ViewBag.TimeSlots = new[]
                {
                    "08:00","09:00","10:00","11:00","13:00","14:00","15:00","16:00"
                }.ToList();
                return View();
            }

            var schedule = new DoctorSchedule
            {
                DoctorId = DoctorId,
                DayOfWeek = DayOfWeek,
                StartTime = TimeOnly.FromTimeSpan(start),
                EndTime = TimeOnly.FromTimeSpan(end),
                SlotDurationMinutes = SlotDurationMinutes,
                IsClosed = IsClosed
            };

            _context.DoctorSchedules.Add(schedule);
            _context.SaveChanges(); // Lưu vào database

            return RedirectToAction("Index");
        }

        // ================= DELETE =================
        public IActionResult Delete(int id)
        {
            var schedule = _context.DoctorSchedules.FirstOrDefault(s => s.ScheduleId == id);
            if (schedule != null)
            {
                _context.DoctorSchedules.Remove(schedule);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // ================= EDIT =================
        [HttpGet]
        public IActionResult EditSchedule(int id)
        {
            var schedule = _context.DoctorSchedules
                                   .AsNoTracking()
                                   .FirstOrDefault(s => s.ScheduleId == id);

            if (schedule == null)
                return NotFound();

            ViewBag.Doctors = _context.Doctors.ToList();
            ViewBag.TimeSlots = new[]
            {
                "08:00","09:00","10:00","11:00","13:00","14:00","15:00","16:00"
            }.ToList();

            return View(schedule);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditSchedule(int ScheduleId, int DoctorId, int DayOfWeek, string StartTime, string EndTime, int SlotDurationMinutes, bool IsClosed = false)
        {
            if (!TimeSpan.TryParse(StartTime, out TimeSpan start))
                ModelState.AddModelError("StartTime", "Invalid Start Time");

            if (!TimeSpan.TryParse(EndTime, out TimeSpan end))
                ModelState.AddModelError("EndTime", "Invalid End Time");

            if (!ModelState.IsValid)
            {
                ViewBag.Doctors = _context.Doctors.ToList();
                ViewBag.TimeSlots = new[]
                {
                    "08:00","09:00","10:00","11:00","13:00","14:00","15:00","16:00"
                }.ToList();
                return View(_context.DoctorSchedules.AsNoTracking().FirstOrDefault(s => s.ScheduleId == ScheduleId));
            }

            var schedule = _context.DoctorSchedules.FirstOrDefault(s => s.ScheduleId == ScheduleId);
            if (schedule == null) return NotFound();

            schedule.DoctorId = DoctorId;
            schedule.DayOfWeek = DayOfWeek;
            schedule.StartTime = TimeOnly.FromTimeSpan(start);
            schedule.EndTime = TimeOnly.FromTimeSpan(end);
            schedule.SlotDurationMinutes = SlotDurationMinutes;
            schedule.IsClosed = IsClosed;

            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
