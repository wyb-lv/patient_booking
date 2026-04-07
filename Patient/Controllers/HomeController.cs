using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Patient.Models;
using Patient.Models.ViewModels;

namespace Patient.Controllers;

[AllowAnonymous]
public class HomeController : Controller
{
    private readonly VmedDbContext _context;
    private readonly ILogger<HomeController> _logger;

    public HomeController(VmedDbContext context, ILogger<HomeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    public IActionResult Index()
    {
        ViewBag.ShowSlider = true;
        
        var model = new HomeViewModel
        {
            // Load popular specialties (limited to 8)
            PopularSpecialties = _context.Specialties
                .Where(s => s.IsActive && s.IsPopular)
                .OrderBy(s => s.SortOrder)
                .Take(8)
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
                
            // Load top doctors based on experience (limited to 8)
            TopDoctors = _context.Doctors
                .Include(d => d.Specialty)
                .Where(d => d.IsActive == true && d.IsAvailable == true)
                .OrderByDescending(d => d.YearsOfExperience)
                .Take(8)
                .Select(d => new DoctorViewModel
                {
                    DoctorId = d.DoctorId,
                    FullName = $"BS. {d.FirstName} {d.LastName}",
                    SpecialtyName = d.Specialty.NameVi,
                    SpecialtyNameEn = d.Specialty.NameEn,
                    ProfileImageUrl = d.ProfileImageUrl,
                    YearsOfExperience = d.YearsOfExperience,
                    IsAvailable = d.IsAvailable
                })
                .ToList()
        };
        
        return View(model);
    }
    
    [HttpPost]
    public IActionResult Search(string search)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return RedirectToAction("Index");
        }

        // Redirect to Appointment with search query
        return RedirectToAction("Index", "Appointment", new { search });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
