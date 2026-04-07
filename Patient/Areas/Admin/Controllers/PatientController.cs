using Patient.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Linq;
using System.Collections.Generic;

namespace Patient.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Administrator")]
    public class PatientController : Controller
    {
        private readonly VmedDbContext _context;

        public PatientController(VmedDbContext context)
        {
            _context = context;
        }

        // GET: List all patients
        public IActionResult Index()
        {
            var patients = _context.Patients.ToList();
            return View(patients);
        }

        // GET: Delete patient
        public IActionResult Delete(int id)
        {
            var patient = _context.Patients.FirstOrDefault(p => p.PatientId == id);
            if (patient != null)
            {
                _context.Patients.Remove(patient);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // GET: Add patient form
        [HttpGet]
        public IActionResult AddPatient()
        {
            var patient = new Models.Patient();
            return View(patient);
        }

        // POST: Add patient
        [HttpPost]
        public IActionResult AddPatient(Models.Patient patient)
        {
            if (ModelState.IsValid)
            {
                patient.CreatedAt = DateTime.Now; // ??t ng�y t?o
                _context.Patients.Add(patient);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(patient);
        }

        // GET: Edit patient form
        [HttpGet]
        public IActionResult EditPatient(int id)
        {
            var patient = _context.Patients.FirstOrDefault(p => p.PatientId == id);
            if (patient == null)
                return NotFound();

            return View(patient);
        }

        // POST: Edit patient
        [HttpPost]
        public IActionResult EditPatient(Models.Patient model)
        {
            var patient = _context.Patients.FirstOrDefault(p => p.PatientId == model.PatientId);
            if (patient != null)
            {
                patient.FirstName = model.FirstName;
                patient.LastName = model.LastName;
                patient.DateOfBirth = model.DateOfBirth;
                patient.Gender = model.Gender;
                patient.PhoneNumber = model.PhoneNumber;
                patient.Address = model.Address;
                patient.ProfileImageUrl = model.ProfileImageUrl;
                patient.IsActive = model.IsActive;

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // POST: Search patient
        [HttpPost]
        public IActionResult SearchPatient(string search)
        {
            var patients = _context.Patients
                                   .Where(p => p.FirstName.Contains(search) || p.LastName.Contains(search))
                                   .ToList();
            return View("Index", patients);
        }
    }
}
