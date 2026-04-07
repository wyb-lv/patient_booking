using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Patient.Models;
using Patient.Models.ViewModels;

namespace Patient.Controllers;

[AllowAnonymous]
public class SpecialtyController : Controller
{
    private readonly VmedDbContext _context;

    public SpecialtyController(VmedDbContext context)
    {
        _context = context;
    }

    public IActionResult Index(string? search, int page = 1, int pageSize = 12)
    {
        ViewBag.ShowSlider = false;
        
        var query = _context.Specialties
            .Where(s => s.IsActive)
            .AsQueryable();
        
        // Apply search filter
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(s => 
                s.NameVi.Contains(search) || 
                s.NameEn.Contains(search) ||
                s.Description.Contains(search));
            ViewBag.SearchQuery = search;
        }
        
        // Get total count for pagination
        var totalSpecialties = query.Count();
        ViewBag.TotalPages = (int)Math.Ceiling(totalSpecialties / (double)pageSize);
        ViewBag.CurrentPage = page;
        
        // Get specialties with doctor count
        var specialties = query
            .OrderBy(s => s.SortOrder)
            .ThenBy(s => s.NameVi)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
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
            .ToList();
        
        return View(specialties);
    }
    
    public IActionResult Details(int id)
    {
        ViewBag.ShowSlider = false;
        
        var specialty = _context.Specialties
            .FirstOrDefault(s => s.SpecialtyId == id && s.IsActive);
        
        if (specialty == null)
        {
            return NotFound();
        }
        
        // Get specialty details
        var specialtyViewModel = new SpecialtyViewModel
        {
            SpecialtyId = specialty.SpecialtyId,
            NameVi = specialty.NameVi,
            NameEn = specialty.NameEn,
            Description = specialty.Description,
            IconClass = specialty.IconClass,
            ColorClass = specialty.ColorClass,
            IsPopular = specialty.IsPopular,
            DoctorCount = _context.Doctors.Count(d => d.SpecialtyId == id && d.IsActive == true)
        };
        
        // Get doctors in this specialty
        var doctors = _context.Doctors
            .Include(d => d.Specialty)
            .Where(d => d.SpecialtyId == id && d.IsActive == true)
            .OrderByDescending(d => d.YearsOfExperience)
            .Select(d => new DoctorViewModel
            {
                DoctorId = d.DoctorId,
                FullName = $"BS. {d.FirstName} {d.LastName}",
                SpecialtyName = d.Specialty.NameVi,
                SpecialtyNameEn = d.Specialty.NameEn,
                ProfileImageUrl = d.ProfileImageUrl,
                YearsOfExperience = d.YearsOfExperience,
                IsAvailable = d.IsAvailable,
                Email = d.Email,
                PhoneNumber = d.PhoneNumber
            })
            .ToList();
        
        // Get services in this specialty
        var services = _context.Services
            .Where(s => s.SpecialtyId == id && s.IsActive)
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
        
        ViewBag.Specialty = specialtyViewModel;
        ViewBag.Doctors = doctors;
        ViewBag.Services = services;
        
        return View(specialtyViewModel);
    }
}

