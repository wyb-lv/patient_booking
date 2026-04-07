using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Patient.Models;

namespace VMed.Areas.Doctor.Controllers
{
    [Area("Doctor")]
    [Authorize(Roles = "Administrator,Doctor")]
    public class DoctorScheduleController : Controller
    {
        private VmedDbContext _context;

        public DoctorScheduleController(VmedDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            string currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            List<DoctorSchedule> schedules;

            if (User.IsInRole("Doctor"))
            {
                // Nếu là Doctor, chỉ lấy lịch trình của chính mình
                schedules = _context.DoctorSchedules
                    .Include(s => s.Doctor)
                    .Where(s => s.Doctor.UserId == currentUserId)
                    .ToList();
            }
            else
            {
                // Nếu là Admin, lấy tất cả
                schedules = _context.DoctorSchedules.Include(s => s.Doctor).ToList();
            }

            return View(schedules);
        }
       
        public IActionResult AddDoctorSchedule()
        {
            string currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            if (User.IsInRole("Doctor"))
            {
                var doctor = _context.Doctors.FirstOrDefault(d => d.UserId == currentUserId);
                if (doctor == null)
                {
                    return NotFound("Doctor profile not found.");
                }
                ViewBag.DoctorId = doctor.DoctorId;
                ViewBag.DoctorName = $"{doctor.FirstName} {doctor.LastName}";
            }
            else
            {
                ViewBag.Doctors = _context.Doctors.Select(d => new { d.DoctorId, d.FirstName, d.LastName }).ToList();
            }

            return View();
        }

        [HttpPost]
        public IActionResult AddDoctorSchedule(DoctorSchedule schedule)
        {
            // Remove navigation property from validation
            ModelState.Remove("Doctor");

            if (ModelState.IsValid)
            {
                // Note: Manually setting ScheduleId because the user's code does this.
                // In a proper Identity setup, this shouldn't be needed.
                schedule.ScheduleId = (_context.DoctorSchedules.Max(s => (int?)s.ScheduleId) ?? 0) + 1;
                _context.DoctorSchedules.Add(schedule);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            // If we got here, something failed, redisplay form
            PopulateDoctorData();

            return View(schedule);
        }

        public IActionResult EditDoctorSchedule(int id)
        {
            var schedule = _context.DoctorSchedules.Find(id);
            if (schedule == null)
            {
                return NotFound();
            }

            PopulateDoctorData();
            if (User.IsInRole("Doctor"))
            {
                var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var doctor = _context.Doctors.FirstOrDefault(d => d.UserId == currentUserId);
                if (schedule.DoctorId != doctor?.DoctorId)
                {
                    return Forbid();
                }
                ViewBag.DoctorName = $"{doctor.FirstName} {doctor.LastName}";
            }
            else
            {
                var doctor = _context.Doctors.FirstOrDefault(d => d.DoctorId == schedule.DoctorId);
                ViewBag.DoctorName = doctor != null ? $"{doctor.FirstName} {doctor.LastName}" : "N/A";
            }

            return View(schedule);
        }

        [HttpPost]
        public IActionResult EditDoctorSchedule(DoctorSchedule schedule)
        {
            ModelState.Remove("Doctor");
            if (ModelState.IsValid)
            {
                _context.DoctorSchedules.Update(schedule);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            PopulateDoctorData();
            return View(schedule);
        }

        private void PopulateDoctorData()
        {
            string currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (User.IsInRole("Doctor"))
            {
                var doctor = _context.Doctors.FirstOrDefault(d => d.UserId == currentUserId);
                if (doctor != null)
                {
                    ViewBag.DoctorId = doctor.DoctorId;
                    ViewBag.DoctorName = $"{doctor.FirstName} {doctor.LastName}";
                }
            }
            else
            {
                ViewBag.Doctors = _context.Doctors.Select(d => new { d.DoctorId, d.FirstName, d.LastName }).ToList();
            }
        }

        public IActionResult UpdateScheduleStatus(int id)
        {
            var schedule = _context.DoctorSchedules.Find(id);
            if (schedule != null)
            {
                // Toggle the IsClosed status
                schedule.IsClosed = !schedule.IsClosed;
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        public IActionResult SearchDoctorSchedule()
        {
            string name = Request.Form["search"].ToString();
            string currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            IQueryable<DoctorSchedule> query = _context.DoctorSchedules.Include(s => s.Doctor);

            if (User.IsInRole("Doctor"))
            {
                query = query.Where(s => s.Doctor.UserId == currentUserId);
            }

            List<DoctorSchedule> menu = query.Where(x => x.DoctorId.ToString().Contains(name)).ToList();

            return View(menu);
        }
    }
}
