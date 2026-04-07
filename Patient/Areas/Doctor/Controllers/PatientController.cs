using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Patient.Models;

namespace Patient.Areas.Doctor.Controllers
{
    [Area("Doctor")]
    [Authorize(Roles = "Administrator,Doctor")]
    public class PatientController : Controller
    {
        private readonly VmedDbContext _context;

        public PatientController(VmedDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            string currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            // Tìm bác sĩ tương ứng với user đang đăng nhập
            var doctor = _context.Doctors.FirstOrDefault(d => d.UserId == currentUserId);
            
            List<Models.Patient> patients = new List<Models.Patient>();

            if (User.IsInRole("Doctor"))
            {
                if (doctor != null)
                {
                    // Lấy danh sách bệnh nhân duy nhất đã từng đặt lịch với bác sĩ này
                    patients = _context.Appointments
                        .Include(a => a.Patient)
                        .Where(a => a.DoctorId == doctor.DoctorId)
                        .Select(a => a.Patient)
                        .Distinct()
                        .ToList();
                }
            }
            else
            {
                // Nếu là Admin, có thể xem toàn bộ bệnh nhân (tùy chọn, hoặc có thể giới hạn)
                patients = _context.Patients.ToList();
            }

            return View(patients);
        }

        public IActionResult Appointments(int id)
        {
            string currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var doctor = _context.Doctors.FirstOrDefault(d => d.UserId == currentUserId);
            
            if (doctor == null) return NotFound();

            var patient = _context.Patients.Find(id);
            if (patient == null) return NotFound();

            var appointments = _context.Appointments
                .Include(a => a.Service)
                .Include(a => a.TimeSlot)
                .Where(a => a.PatientId == id && a.DoctorId == doctor.DoctorId)
                .OrderByDescending(a => a.AppointmentDate)
                .ThenByDescending(a => a.AppointmentTime)
                .ToList();

            ViewBag.PatientName = $"{patient.FirstName} {patient.LastName}";
            return View(appointments);
        }
    }
}
