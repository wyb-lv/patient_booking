using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Patient.Models;
using Patient.Models.ViewModels;

namespace Patient.Controllers;

[AllowAnonymous]
public class DoctorController : Controller
{
    private readonly VmedDbContext _context;

    public DoctorController(VmedDbContext context)
    {
        _context = context;
    }

    public IActionResult Index(string? search, int? specialtyId, int page = 1, int pageSize = 9)
    {
        ViewBag.ShowSlider = false;
        
        var query = _context.Doctors
            .Include(d => d.Specialty)
            .Where(d => d.IsActive == true)
            .AsQueryable();
        
        // Apply search filter
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(d => 
                d.FirstName.Contains(search) || 
                d.LastName.Contains(search) || 
                d.Email.Contains(search) ||
                d.Specialty.NameVi.Contains(search) ||
                d.Specialty.NameEn.Contains(search));
            ViewBag.SearchQuery = search;
        }
        
        // Apply specialty filter
        if (specialtyId.HasValue)
        {
            query = query.Where(d => d.SpecialtyId == specialtyId.Value);
            ViewBag.SpecialtyId = specialtyId;
        }
        
        // Get total count for pagination
        var totalDoctors = query.Count();
        ViewBag.TotalPages = (int)Math.Ceiling(totalDoctors / (double)pageSize);
        ViewBag.CurrentPage = page;
        
        // Get doctors for current page
        var doctors = query
            .OrderBy(d => d.LastName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(d => new DoctorViewModel
            {
                DoctorId = d.DoctorId,
                FullName = $"BS. {d.FirstName} {d.LastName}",
                SpecialtyName = d.Specialty.NameVi,
                SpecialtyNameEn = d.Specialty.NameEn,
                Email = d.Email,
                PhoneNumber = d.PhoneNumber,
                YearsOfExperience = d.YearsOfExperience,
                ProfileImageUrl = d.ProfileImageUrl,
                IsAvailable = d.IsAvailable,
                Description = d.Description
            })
            .ToList();
        
        // Load specialties for filter dropdown
        ViewBag.Specialties = _context.Specialties
            .Where(s => s.IsActive)
            .OrderBy(s => s.NameVi)
            .Select(s => new SpecialtyViewModel
            {
                SpecialtyId = s.SpecialtyId,
                NameVi = s.NameVi,
                NameEn = s.NameEn
            })
            .ToList();
        
        return View(doctors);
    }
    
    public IActionResult DoctorInfo(int id)
    {
        ViewBag.ShowSlider = false;
        
        var doctor = _context.Doctors
            .Include(d => d.Specialty)
            .Include(d => d.DoctorSchedules)
            .FirstOrDefault(d => d.DoctorId == id && d.IsActive == true);
        
        if (doctor == null)
        {
            return NotFound();
        }
        
        var model = new DoctorViewModel
        {
            DoctorId = doctor.DoctorId,
            FullName = $"BS. {doctor.FirstName} {doctor.LastName}",
            SpecialtyName = doctor.Specialty.NameVi,
            SpecialtyNameEn = doctor.Specialty.NameEn,
            Email = doctor.Email,
            PhoneNumber = doctor.PhoneNumber,
            YearsOfExperience = doctor.YearsOfExperience,
            ProfileImageUrl = doctor.ProfileImageUrl,
            IsAvailable = doctor.IsAvailable,
            Qualification = doctor.Qualification,
            Description = doctor.Description,

            // Working hours
            WorkingHours = doctor.DoctorSchedules
                .OrderBy(s => s.DayOfWeek)
                .Select(s => new DoctorScheduleViewModel
                {
                    DayName = GetDayName(s.DayOfWeek),
                    StartTime = s.StartTime.ToString("HH:mm"),
                    EndTime = s.EndTime.ToString("HH:mm"),
                    IsClosed = s.IsClosed
                })
                .ToList()
        };

        
        return View(model);
    }
    
    private static string GetDayName(int dayOfWeek)
    {
        return dayOfWeek switch
        {
            1 => "Thứ Hai",
            2 => "Thứ Ba",
            3 => "Thứ Tư",
            4 => "Thứ Năm",
            5 => "Thứ Sáu",
            6 => "Thứ Bảy",
            0 => "Chủ Nhật",
            _ => ""
        };
    }
}
