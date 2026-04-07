using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Patient.Models;

namespace VMed.Areas.Doctor.Controllers
{
    [Area("Doctor")]
    [Authorize(Roles = "Administrator,Doctor")]
    public class AppointmentController : Controller
    {
        private readonly VmedDbContext _context;

        public AppointmentController(VmedDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string patientName, DateTime? date)
        {
            string currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var doctor = _context.Doctors.FirstOrDefault(d => d.UserId == currentUserId);

            if (doctor == null && !User.IsInRole("Administrator"))
            {
                return NotFound("Doctor profile not found.");
            }

            var query = _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Service)
                .Include(a => a.TimeSlot)
                .AsQueryable();

            if (User.IsInRole("Doctor") && doctor != null)
            {
                query = query.Where(a => a.DoctorId == doctor.DoctorId);
            }

            if (!string.IsNullOrEmpty(patientName))
            {
                query = query.Where(a => a.Patient.FirstName.Contains(patientName) || a.Patient.LastName.Contains(patientName));
            }

            if (date.HasValue)
            {
                var targetDate = DateOnly.FromDateTime(date.Value);
                query = query.Where(a => a.AppointmentDate == targetDate);
            }

            var appointments = query.OrderByDescending(a => a.AppointmentDate)
                                   .ThenByDescending(a => a.AppointmentTime)
                                   .ToList();

            ViewBag.PatientName = patientName;
            ViewBag.Date = date?.ToString("yyyy-MM-dd");

            return View(appointments);
        }



        [HttpGet]
        public IActionResult EditAppointment(int id)
        {
            var appointment = _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Include(a => a.Service)
                .Include(a => a.TimeSlot)
                .FirstOrDefault(a => a.AppointmentId == id);

            if (appointment == null) return NotFound();

            ViewBag.Patients = _context.Patients.ToList();
            ViewBag.Doctors = _context.Doctors.ToList();
            ViewBag.Services = _context.Services.ToList();
            ViewBag.TimeSlots = _context.TimeSlots.ToList();

            return View(appointment);
        }

        [HttpPost]
        public IActionResult EditAppointment(Appointment model)
        {
            var appointment = _context.Appointments.FirstOrDefault(a => a.AppointmentId == model.AppointmentId);
            if (appointment != null)
            {
                appointment.PatientId = model.PatientId;
                appointment.DoctorId = model.DoctorId;
                appointment.ServiceId = model.ServiceId;
                appointment.TimeSlotId = model.TimeSlotId;
                appointment.AppointmentDate = model.AppointmentDate;
                appointment.AppointmentTime = model.AppointmentTime;
                appointment.Title = model.Title;
                appointment.BookingCode = model.BookingCode;
                appointment.Notes = model.Notes;
                appointment.Status = model.Status;
                appointment.CancellationReason = model.CancellationReason;
                appointment.UpdatedAt = DateTime.Now;

                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateStatus(int id, string status)
        {
            var appointment = _context.Appointments.Find(id);
            if (appointment != null)
            {
                appointment.Status = status;
                appointment.UpdatedAt = DateTime.Now;
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Cập nhật trạng thái cuộc hẹn thành công!";
            }
            return RedirectToAction("Index");
        }
    }
}
