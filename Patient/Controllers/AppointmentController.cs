using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Patient.Areas.Identity.Data;
using Patient.Models;
using Patient.Models.ViewModels;

namespace Patient.Controllers;

[Authorize]
public class AppointmentController : Controller
{
    private readonly VmedDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public AppointmentController(VmedDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public IActionResult Index(DateOnly? filterDate, string? search)
    {
        ViewBag.ShowSlider = false;

        // Get current user's patient record
        var currentUser = _userManager.GetUserAsync(User).Result;
        if (currentUser == null)
        {
            return RedirectToPage("/Account/Login", new { area = "Identity" });
        }

        var patient = _context.Patients
            .FirstOrDefault(p => p.UserId == currentUser.Id);

        if (patient == null)
        {
            ViewBag.ErrorMessage = "Không tìm thấy thông tin bệnh nhân.";
            return View(new List<AppointmentViewModel>());
        }

        var query = _context.Appointments
            .Include(a => a.Doctor)
                .ThenInclude(d => d.Specialty)
            .Include(a => a.Service)
            .Where(a => a.PatientId == patient.PatientId)
            .AsQueryable();

        // Apply search filter if provided
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(a =>
                a.Title.Contains(search) ||
                a.Doctor.FirstName.Contains(search) ||
                a.Doctor.LastName.Contains(search) ||
                a.Doctor.Email.Contains(search) ||
                a.BookingCode.Contains(search));
            ViewBag.SearchQuery = search;
        }

        // Apply date filter if provided
        if (filterDate.HasValue)
        {
            query = query.Where(a => a.AppointmentDate == filterDate.Value);
            ViewBag.FilterDate = filterDate.Value.ToString("yyyy-MM-dd");
        }

        var appointmentList = query
            .OrderByDescending(a => a.AppointmentDate)
            .ThenByDescending(a => a.AppointmentTime)
            .ToList();

        var appointments = appointmentList
            .Select(a => new AppointmentViewModel
            {
                AppointmentId = a.AppointmentId,
                BookingCode = a.BookingCode,
                Title = a.Title,
                DoctorName = $"BS. {a.Doctor.FirstName} {a.Doctor.LastName}",
                SpecialtyName = a.Doctor.Specialty.NameVi,
                ServiceName = a.Service.NameVi,
                AppointmentDate = a.AppointmentDate,
                AppointmentTime = a.AppointmentTime,
                Status = a.Status,
                Notes = a.Notes,
                CancellationReason = a.CancellationReason,
                CreatedAt = a.CreatedAt
            })
            .ToList();
        
        return View(appointments);
    }
    

    public IActionResult Details(int id)
    {
        ViewBag.ShowSlider = false;

        var currentUser = _userManager.GetUserAsync(User).Result;
        if (currentUser == null)
        {
            return RedirectToPage("/Account/Login", new { area = "Identity" });
        }

        var patient = _context.Patients
            .Include(p => p.User)
            .FirstOrDefault(p => p.UserId == currentUser.Id);

        if (patient == null)
        {
            return NotFound();
        }

        var appointment = _context.Appointments
            .Include(a => a.Doctor)
                .ThenInclude(d => d.Specialty)
            .Include(a => a.Service)
            .FirstOrDefault(a => a.AppointmentId == id && a.PatientId == patient.PatientId);

        if (appointment == null)
        {
            return NotFound();
        }

        var model = new AppointmentViewModel
        {
            AppointmentId = appointment.AppointmentId,
            BookingCode = appointment.BookingCode,
            Title = appointment.Title,
            DoctorName = $"BS. {appointment.Doctor.FirstName} {appointment.Doctor.LastName}",
            SpecialtyName = appointment.Doctor.Specialty.NameVi,
            ServiceName = appointment.Service?.NameVi ?? "N/A",
            AppointmentDate = appointment.AppointmentDate,
            AppointmentTime = appointment.AppointmentTime,
            Status = appointment.Status,
            Notes = appointment.Notes,
            CancellationReason = appointment.CancellationReason,
            CreatedAt = appointment.CreatedAt,
            UpdatedAt = appointment.UpdatedAt,

            // Additional details
            DoctorEmail = appointment.Doctor.Email,
            DoctorPhone = appointment.Doctor.PhoneNumber,
            DoctorProfileImage = appointment.Doctor.ProfileImageUrl,
            ServiceDescription = appointment.Service?.Description,
            ServicePrice = appointment.Service?.BaseFee,
            ServiceDuration = 30, // Default duration
            PatientName = $"{patient.FirstName} {patient.LastName}",
            PatientEmail = patient.User?.Email,
            PatientPhone = patient.PhoneNumber
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, string cancellationReason)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
        {
            return RedirectToPage("/Account/Login", new { area = "Identity" });
        }

        var patient = _context.Patients
            .FirstOrDefault(p => p.UserId == currentUser.Id);

        if (patient == null)
        {
            TempData["ErrorMessage"] = "Không tìm thấy thông tin bệnh nhân.";
            return RedirectToAction("Index");
        }

        var appointment = _context.Appointments
            .Include(a => a.Doctor)
            .FirstOrDefault(a => a.AppointmentId == id && a.PatientId == patient.PatientId);

        if (appointment == null)
        {
            TempData["ErrorMessage"] = "Không tìm thấy lịch hẹn.";
            return RedirectToAction("Index");
        }

        // Check if appointment can be cancelled
        if (appointment.Status == "Cancelled")
        {
            TempData["ErrorMessage"] = "Lịch hẹn này đã được hủy trước đó.";
            return RedirectToAction("Details", new { id });
        }

        if (appointment.Status == "Completed")
        {
            TempData["ErrorMessage"] = "Không thể hủy lịch hẹn đã hoàn thành.";
            return RedirectToAction("Details", new { id });
        }

        // Validate cancellation reason
        if (string.IsNullOrWhiteSpace(cancellationReason))
        {
            TempData["ErrorMessage"] = "Vui lòng nhập lý do hủy lịch hẹn.";
            return RedirectToAction("Details", new { id });
        }

        // Update appointment status
        appointment.Status = "Cancelled";
        appointment.CancellationReason = cancellationReason;
        appointment.UpdatedAt = DateTime.Now;

        _context.SaveChanges();

        // TODO: Send notification to doctor (implement email/notification service later)
        // await SendCancellationNotificationToDoctor(appointment);

        TempData["SuccessMessage"] = "Lịch hẹn đã được hủy thành công.";
        return RedirectToAction("Details", new { id });
    }
}
