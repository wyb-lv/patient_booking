using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Patient.Areas.Identity.Data;
using Patient.Models;
using Patient.Models.ViewModels;

namespace Patient.Controllers
{
    [Authorize]
    public class SettingController : Controller
    {
        private readonly VmedDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public SettingController(VmedDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Settings Index
        public IActionResult Index()
        {
            ViewBag.ShowSlider = false;
            return View();
        }

        // GET: View Profile Details
        public async Task<IActionResult> ViewProfile()
        {
            ViewBag.ShowSlider = false;

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return RedirectToPage("/Account/Login", new { area = "Identity" });
            }

            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.UserId == currentUser.Id);

            if (patient == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy thông tin bệnh nhân.";
                return RedirectToAction("Index");
            }

            var model = new UserProfileViewModel
            {
                PatientId = patient.PatientId,
                FirstName = patient.FirstName,
                LastName = patient.LastName,
                DateOfBirth = patient.DateOfBirth ?? DateOnly.MinValue,
                Gender = patient.Gender ?? "",
                PhoneNumber = patient.PhoneNumber ?? "",
                Address = patient.Address,
                ProfileImageUrl = patient.ProfileImageUrl,
                Email = currentUser.Email ?? ""
            };

            return View(model);
        }

        // GET: Edit Profile
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            ViewBag.ShowSlider = false;

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return RedirectToPage("/Account/Login", new { area = "Identity" });
            }

            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.UserId == currentUser.Id);

            if (patient == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy thông tin bệnh nhân.";
                return RedirectToAction("Index");
            }

            var model = new UserProfileViewModel
            {
                PatientId = patient.PatientId,
                FirstName = patient.FirstName,
                LastName = patient.LastName,
                DateOfBirth = patient.DateOfBirth ?? DateOnly.MinValue,
                Gender = patient.Gender ?? "",
                PhoneNumber = patient.PhoneNumber ?? "",
                Address = patient.Address,
                ProfileImageUrl = patient.ProfileImageUrl,
                Email = currentUser.Email ?? ""
            };

            return View(model);
        }

        // POST: Edit Profile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(UserProfileViewModel model)
        {
            ViewBag.ShowSlider = false;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return RedirectToPage("/Account/Login", new { area = "Identity" });
            }

            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.UserId == currentUser.Id);

            if (patient == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy thông tin bệnh nhân.";
                return RedirectToAction("Index");
            }

            // Update patient information
            patient.FirstName = model.FirstName;
            patient.LastName = model.LastName;
            patient.DateOfBirth = model.DateOfBirth;
            patient.Gender = model.Gender;
            patient.PhoneNumber = model.PhoneNumber;
            patient.Address = model.Address;

            // Update user information
            currentUser.FirstName = model.FirstName;
            currentUser.LastName = model.LastName;
            currentUser.PhoneNumber = model.PhoneNumber;
            currentUser.Address = model.Address;

            try
            {
                await _context.SaveChangesAsync();
                await _userManager.UpdateAsync(currentUser);

                TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
                return RedirectToAction("ViewProfile");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi cập nhật thông tin.";
                return View(model);
            }
        }

        // GET: Change Password - Redirect to Identity Area
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return RedirectToPage("/Account/Manage/ChangePassword", new { area = "Identity" });
        }
    }
}
