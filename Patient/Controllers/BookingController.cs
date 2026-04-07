using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Patient.Areas.Identity.Data;
using Patient.Models;
using Patient.Models.ViewModels;

namespace Patient.Controllers;

[Authorize]
public class BookingController : Controller
{
    private readonly VmedDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public BookingController(VmedDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public IActionResult Index(string? search, int? specialtyId)
    {
        ViewBag.ShowSlider = false;
        
        var model = new BookingViewModel
        {
            Specialties = _context.Specialties
                .Where(s => s.IsActive)
                .OrderBy(s => s.SortOrder)
                .Select(s => new SpecialtyViewModel
                {
                    SpecialtyId = s.SpecialtyId,
                    NameVi = s.NameVi,
                    NameEn = s.NameEn,
                    Description = s.Description,
                    IconClass = s.IconClass,
                    ColorClass = s.ColorClass,
                    IsPopular = s.IsPopular,
                    DoctorCount = s.Doctors.Count(d => d.IsActive == true)
                })
                .ToList(),
                
            SelectedSpecialtyId = specialtyId
        };
        
        // If a specialty is selected, load doctors for that specialty
        if (specialtyId.HasValue)
        {
            model.Doctors = GetDoctorsBySpecialty(specialtyId.Value, search);
        }
        
        ViewBag.SearchQuery = search;
        return View(model);
    }
    
    public IActionResult SelectDoctor(int specialtyId)
    {
        ViewBag.ShowSlider = false;
        
        var specialty = _context.Specialties
            .FirstOrDefault(s => s.SpecialtyId == specialtyId && s.IsActive);
        
        if (specialty == null)
        {
            return NotFound();
        }
        
        var model = new BookingViewModel
        {
            SelectedSpecialtyId = specialtyId,
            Doctors = GetDoctorsBySpecialty(specialtyId, null),
            CurrentStep = 2
        };
        
        ViewBag.SpecialtyName = specialty.NameVi;
        return View(model);
    }
    
    public IActionResult SelectTimeSlot(int doctorId, DateOnly? selectedDate)
    {
        ViewBag.ShowSlider = false;
        
        var doctor = _context.Doctors
            .Include(d => d.Specialty)
            .FirstOrDefault(d => d.DoctorId == doctorId && d.IsActive == true);
        
        if (doctor == null)
        {
            return NotFound();
        }
        
        var targetDate = selectedDate ?? DateOnly.FromDateTime(DateTime.Now);
        
        // Get time slots for this doctor on the selected date
        var timeSlots = _context.TimeSlots
            .Where(t => t.DoctorId == doctorId && t.SlotDate == targetDate)
            .OrderBy(t => t.StartTime)
            .ToList();
        
        // Get existing appointments for this doctor on the selected date
        var existingAppointments = _context.Appointments
            .Where(a => a.DoctorId == doctorId && 
                       a.AppointmentDate == targetDate &&
                       a.Status != "Cancelled")
            .Select(a => a.TimeSlotId)
            .ToList();
        
        var model = new BookingViewModel
        {
            SelectedDoctorId = doctorId,
            SelectedDate = targetDate,
            CurrentStep = 3,
            AvailableTimeSlots = timeSlots.Select(t => new TimeSlotViewModel
            {
                TimeSlotId = t.TimeSlotId,
                StartTime = t.StartTime,
                EndTime = t.EndTime,
                IsAvailable = !existingAppointments.Contains(t.TimeSlotId)
            }).ToList()
        };
        
        ViewBag.DoctorName = $"BS. {doctor.FirstName} {doctor.LastName}";
        ViewBag.SpecialtyName = doctor.Specialty.NameVi;
        return View(model);
    }
    
    public IActionResult BookingForm(int doctorId, int timeSlotId, DateOnly appointmentDate)
    {
        ViewBag.ShowSlider = false;
        
        var doctor = _context.Doctors
            .Include(d => d.Specialty)
            .FirstOrDefault(d => d.DoctorId == doctorId);
        
        var timeSlot = _context.TimeSlots
            .FirstOrDefault(t => t.TimeSlotId == timeSlotId);
        
        if (doctor == null || timeSlot == null)
        {
            return NotFound();
        }
        
        // Load services for the doctor's specialty
        var services = _context.Services
            .Where(s => s.SpecialtyId == doctor.SpecialtyId && s.IsActive)
            .Select(s => new ServiceViewModel
            {
                ServiceId = s.ServiceId,
                NameVi = s.NameVi,
                NameEn = s.NameEn,
                Description = s.Description,
                Price = s.BaseFee,
                Duration = 30
            })
            .ToList();

        
        var model = new BookingViewModel
        {
            SelectedDoctorId = doctorId,
            SelectedTimeSlotId = timeSlotId,
            SelectedDate = appointmentDate,
            Services = services,
            CurrentStep = 4
        };
        
        ViewBag.DoctorName = $"BS. {doctor.FirstName} {doctor.LastName}";
        ViewBag.AppointmentTime = $"{timeSlot.StartTime:HH:mm} - {timeSlot.EndTime:HH:mm}";
        ViewBag.AppointmentDate = appointmentDate.ToString("dd/MM/yyyy");
        
        return View(model);
    }
    
    [HttpPost]
    public IActionResult ConfirmBooking(BookingViewModel model)
    {
        if (!ModelState.IsValid)
        {
            // Reload services if validation fails
            var doctor = _context.Doctors.Find(model.SelectedDoctorId);
            if (doctor != null)
            {
                model.Services = _context.Services
                    .Where(s => s.SpecialtyId == doctor.SpecialtyId && s.IsActive)
                    .Select(s => new ServiceViewModel
                    {
                        ServiceId = s.ServiceId,
                        NameVi = s.NameVi,
                        Price = s.BaseFee,
                        Duration = 30
                    })
                    .ToList();
            }
            return View("BookingForm", model);
        }
        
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
            ModelState.AddModelError("", "Không tìm thấy thông tin bệnh nhân.");
            return View("BookingForm", model);
        }
        
        // Get service and time slot
        var service = _context.Services.Find(model.ServiceId);
        var timeSlot = _context.TimeSlots.Find(model.SelectedTimeSlotId);
        
        if (service == null || timeSlot == null)
        {
            ModelState.AddModelError("", "Thông tin đặt lịch không hợp lệ.");
            return View("BookingForm", model);
        }
        
        // Check if time slot is still available
        var isSlotTaken = _context.Appointments
            .Any(a => a.DoctorId == model.SelectedDoctorId &&
                     a.AppointmentDate == model.SelectedDate &&
                     a.TimeSlotId == model.SelectedTimeSlotId &&
                     a.Status != "Cancelled");
        
        if (isSlotTaken)
        {
            ModelState.AddModelError("", "Khung giờ này đã được đặt. Vui lòng chọn khung giờ khác.");
            return RedirectToAction("SelectTimeSlot", new { doctorId = model.SelectedDoctorId, selectedDate = model.SelectedDate });
        }
        
        // Create appointment
        var appointment = new Appointment
        {
            BookingCode = GenerateBookingCode(),
            PatientId = patient.PatientId,
            DoctorId = model.SelectedDoctorId!.Value,
            ServiceId = model.ServiceId,
            TimeSlotId = model.SelectedTimeSlotId,
            Title = model.Title,
            AppointmentDate = model.SelectedDate!.Value,
            AppointmentTime = timeSlot.StartTime,
            Status = "Pending",
            Notes = model.Notes,
            CreatedAt = DateTime.Now
        };

        
        _context.Appointments.Add(appointment);
        _context.SaveChanges();
        
        return RedirectToAction("Confirmation", new { id = appointment.AppointmentId });
    }
    
    public IActionResult Confirmation(int id)
    {
        ViewBag.ShowSlider = false;
        
        var appointment = _context.Appointments
            .Include(a => a.Doctor)
                .ThenInclude(d => d.Specialty)
            .Include(a => a.Service)
            .Include(a => a.TimeSlot)
            .FirstOrDefault(a => a.AppointmentId == id);
        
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
            ServiceName = appointment.Service.NameVi,
            AppointmentDate = appointment.AppointmentDate,
            AppointmentTime = appointment.AppointmentTime,
            Status = appointment.Status,
            Notes = appointment.Notes,
            CreatedAt = appointment.CreatedAt
        };
        
        return View(model);
    }
    
    private List<DoctorViewModel> GetDoctorsBySpecialty(int specialtyId, string? search)
    {
        var query = _context.Doctors
            .Include(d => d.Specialty)
            .Where(d => d.SpecialtyId == specialtyId && d.IsActive == true)
            .AsQueryable();
        
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(d => 
                d.FirstName.Contains(search) || 
                d.LastName.Contains(search) ||
                d.Email.Contains(search));
        }
        
        var doctorList = query
            .OrderByDescending(d => d.IsAvailable)
            .ToList();

        return doctorList
            .Select(d => new DoctorViewModel
            {
                DoctorId = d.DoctorId,
                FullName = $"BS. {d.FirstName} {d.LastName}",
                SpecialtyName = d.Specialty.NameVi,
                Email = d.Email,
                YearsOfExperience = d.YearsOfExperience,
                ProfileImageUrl = d.ProfileImageUrl,
                IsAvailable = d.IsAvailable,
                Description = d.Description
            })
            .ToList();
    }
    
    private static string GenerateBookingCode()
    {
        return $"BK{DateTime.Now:yyyyMMdd}{Random.Shared.Next(1000, 9999)}";
    }
}
