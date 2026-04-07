using Patient.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using Patient.Areas.Identity.Data;
using System.Threading.Tasks;

namespace Patient.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Administrator")]
    public class DoctorController : Controller
    {
        private readonly VmedDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public DoctorController(VmedDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public IActionResult Index()
        {
            var doctors = _context.Doctors
                                  .Include(d => d.Specialty)
                                  .ToList();
            return View(doctors);
        }

        public IActionResult Delete(int id)
        {
            var doctor = _context.Doctors.FirstOrDefault(x => x.DoctorId == id);
            if (doctor != null)
            {
                _context.Doctors.Remove(doctor);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult AddDoctor()
        {
            ViewBag.Specialties = _context.Specialties.ToList();
            return View(new Models.Doctor());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddDoctor(Models.Doctor model)
        {
            string password = Request.Form["Password"].ToString();
            
            ModelState.Remove("UserId");  
            ModelState.Remove("Specialty");
            ModelState.Remove("User");
            ModelState.Remove("Appointments");
            ModelState.Remove("DoctorSchedules");
            ModelState.Remove("TimeSlots");
            
            if (string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("Password", "Password is required for the new doctor account.");
            }
            
            if (!ModelState.IsValid)
            {
                ViewBag.Specialties = _context.Specialties.ToList();
                return View(model);
            }

            // 1. Create Identity User
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                PhoneNumber = model.PhoneNumber,
                EmailConfirmed = true 
            };

            var result = await _userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                ViewBag.Specialties = _context.Specialties.ToList();
                return View(model);
            }

            // 2. Assign "Doctor" Role
            if (!await _roleManager.RoleExistsAsync("Doctor"))
            {
                await _roleManager.CreateAsync(new IdentityRole("Doctor"));
            }
            await _userManager.AddToRoleAsync(user, "Doctor");

            // 3. Create Doctor Record
            model.UserId = user.Id;
            model.CreatedAt = DateTime.Now;
            
            var maxDoctorId = _context.Doctors.Any() ? _context.Doctors.Max(d => d.DoctorId) : 0;
            var nextDoctorId = maxDoctorId + 1;

            var specialty = _context.Specialties.FirstOrDefault(s => s.SpecialtyId == model.SpecialtyId);
            if (specialty == null)
            {
                ModelState.AddModelError("SpecialtyId", "Selected Specialty does not exist.");
                ViewBag.Specialties = _context.Specialties.ToList();
                return View(model);
            }

            try
            {
                var doctorToAdd = new Models.Doctor
                {
                    DoctorId = nextDoctorId,  
                    UserId = model.UserId,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    SpecialtyId = model.SpecialtyId,
                    Qualification = model.Qualification,
                    Description = model.Description,
                    YearsOfExperience = model.YearsOfExperience,
                    ProfileImageUrl = model.ProfileImageUrl,
                    IsAvailable = model.IsAvailable ?? true,
                    IsActive = model.IsActive ?? true,
                    CreatedAt = model.CreatedAt
                };

                _context.Doctors.Add(doctorToAdd);
                _context.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                // Rollback user creation if doctor record fails? 
                // In a real app we'd use a transaction, but Identity and EF Context might be different.
                ModelState.AddModelError("", "Cannot save doctor details. " + ex.InnerException?.Message);
                ViewBag.Specialties = _context.Specialties.ToList();
                return View(model);
            }

            return RedirectToAction("Index");
        }



        // ================= EDIT (GET) =================
        [HttpGet]
        public IActionResult EditDoctor(int id)
        {
            var doctor = _context.Doctors.FirstOrDefault(x => x.DoctorId == id);
            if (doctor == null)
                return NotFound();

            ViewBag.Specialties = _context.Specialties.ToList();
            return View(doctor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDoctor(Models.Doctor model)
        {
            ModelState.Remove("Specialty");
            ModelState.Remove("User");
            ModelState.Remove("Appointments");
            ModelState.Remove("DoctorSchedules");
            ModelState.Remove("TimeSlots");
            
            var doctor = await _context.Doctors.FirstOrDefaultAsync(x => x.DoctorId == model.DoctorId);
            if (doctor == null)
                return NotFound();

            // Update Doctor fields
            doctor.FirstName = model.FirstName;
            doctor.LastName = model.LastName;
            doctor.Email = model.Email;
            doctor.PhoneNumber = model.PhoneNumber;
            doctor.SpecialtyId = model.SpecialtyId;
            doctor.Qualification = model.Qualification;
            doctor.Description = model.Description;
            doctor.YearsOfExperience = model.YearsOfExperience;
            doctor.ProfileImageUrl = model.ProfileImageUrl;
            doctor.IsAvailable = model.IsAvailable ?? true;
            doctor.IsActive = model.IsActive ?? true;

            try
            {
                await _context.SaveChangesAsync();
                
                // Sync with ApplicationUser if it exists
                if (!string.IsNullOrEmpty(doctor.UserId))
                {
                    var user = await _userManager.FindByIdAsync(doctor.UserId);
                    if (user != null)
                    {
                        user.FirstName = model.FirstName;
                        user.LastName = model.LastName;
                        user.Email = model.Email;
                        user.UserName = model.Email;
                        user.PhoneNumber = model.PhoneNumber;
                        
                        await _userManager.UpdateAsync(user);
                    }
                }
            }
            catch (DbUpdateException ex)
            {
                ModelState.AddModelError("", "Cannot update doctor. " + ex.InnerException?.Message);
                ViewBag.Specialties = _context.Specialties.ToList();
                return View(model);
            }

            return RedirectToAction("Index");
        }

        // ================= SEARCH =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SearchDoctor()
        {
            string name = Request.Form["search"].ToString();
            var doctors = _context.Doctors
                                  .Include(d => d.Specialty)
                                  .Where(x => x.FirstName.Contains(name) || x.LastName.Contains(name))
                                  .ToList();
            return View("Index", doctors);
        }
    }
}
