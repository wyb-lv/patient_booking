using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Patient.Models;

namespace Patient.Areas.Doctor.Controllers
{
    [Area("Doctor")]
    [Authorize(Roles = "Administrator,Doctor")]
    public class DoctorController : Controller
    {
        private VmedDbContext _context;

        public DoctorController(VmedDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            string currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            List<Models.Doctor> doctors;

            if (User.IsInRole("Doctor"))
            {
                // Nếu là Doctor, chỉ lấy thông tin của chính mình và hiển thị trong danh sách
                doctors = _context.Doctors
                    .Include(d => d.Specialty)
                    .Where(d => d.UserId == currentUserId)
                    .ToList();
            }
            else
            {
                // Nếu là Admin, hiện toàn bộ danh sách
                doctors = _context.Doctors
                    .Include(d => d.Specialty)
                    .ToList();
            }

            return View(doctors);
        }
        
        public IActionResult SearchDoctor()
        {
            string name = Request.Form["search"].ToString();

            List<Models.Doctor> menu = _context.Doctors
                .Include(d => d.Specialty)
                .Where(x => x.LastName.Contains(name) || x.FirstName.Contains(name)).ToList();

            return View(menu);
        }

        [HttpGet]
        public IActionResult EditDoctor(int id)
        {
            string currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var doctor = _context.Doctors.Find(id);

            if (doctor == null)
            {
                return NotFound();
            }

            // Nếu là Doctor, đảm bảo họ chỉ xem được thông tin của chính mình
            if (User.IsInRole("Doctor") && doctor.UserId != currentUserId)
            {
                return Forbid();
            }

            // Load specialties for dropdown (Admin only)
            if (User.IsInRole("Administrator"))
            {
                ViewBag.Specialties = _context.Specialties.ToList();
            }

            return View(doctor);
        }

        [HttpPost]
        public async Task<IActionResult> EditDoctor(Models.Doctor doctor, string currentPassword, string newPassword, string confirmPassword)
        {
            string currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            // Remove navigation properties from validation
            ModelState.Remove("User");
            ModelState.Remove("Specialty");
            ModelState.Remove("Appointments");
            ModelState.Remove("DoctorSchedules");
            ModelState.Remove("TimeSlots");

            var existingDoctor = _context.Doctors.Find(doctor.DoctorId);
            
            if (existingDoctor == null)
            {
                return NotFound();
            }

            // Nếu là Doctor, đảm bảo họ chỉ sửa được thông tin của chính mình
            if (User.IsInRole("Doctor") && existingDoctor.UserId != currentUserId)
            {
                return Forbid();
            }

            if (User.IsInRole("Administrator"))
            {
                // Admin can update all fields
                existingDoctor.FirstName = doctor.FirstName;
                existingDoctor.LastName = doctor.LastName;
                existingDoctor.Email = doctor.Email;
                existingDoctor.PhoneNumber = doctor.PhoneNumber;
                existingDoctor.SpecialtyId = doctor.SpecialtyId;
                existingDoctor.Qualification = doctor.Qualification;
                existingDoctor.YearsOfExperience = doctor.YearsOfExperience;
                existingDoctor.ProfileImageUrl = doctor.ProfileImageUrl;
                existingDoctor.IsAvailable = doctor.IsAvailable;
                existingDoctor.IsActive = doctor.IsActive;
            }
            else if (User.IsInRole("Doctor"))
            {
                // Doctor can only update phone and profile image via this form
                existingDoctor.PhoneNumber = doctor.PhoneNumber;
                existingDoctor.ProfileImageUrl = doctor.ProfileImageUrl;

                // Update password if provided
                if (!string.IsNullOrEmpty(newPassword))
                {
                    if (string.IsNullOrEmpty(currentPassword))
                    {
                        ModelState.AddModelError("", "Mật khẩu hiện tại là bắt buộc để thay đổi mật khẩu.");
                        return View(doctor);
                    }

                    if (newPassword != confirmPassword)
                    {
                        ModelState.AddModelError("", "Mật khẩu mới và xác nhận không khớp.");
                        return View(doctor);
                    }

                    // Get user from AspNetUsers
                    var user = await _context.AspNetUsers.FindAsync(currentUserId);
                    if (user == null)
                    {
                        return NotFound("Không tìm thấy người dùng.");
                    }

                    // Verify current password
                    var passwordHasher = new Microsoft.AspNetCore.Identity.PasswordHasher<AspNetUser>();
                    var verifyResult = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, currentPassword);

                    if (verifyResult == Microsoft.AspNetCore.Identity.PasswordVerificationResult.Failed)
                    {
                        ModelState.AddModelError("", "Mật khẩu hiện tại không chính xác.");
                        return View(doctor);
                    }

                    // Hash and update new password
                    user.PasswordHash = passwordHasher.HashPassword(user, newPassword);
                    user.SecurityStamp = Guid.NewGuid().ToString();
                }
            }

            _context.SaveChanges();
            TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
            
            if (User.IsInRole("Doctor"))
            {
                return RedirectToAction("Index"); // Will redirect back to EditDoctor via Index
            }
            
            return RedirectToAction("Index");
        }
    }
}
