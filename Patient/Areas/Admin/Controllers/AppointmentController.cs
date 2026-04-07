using Patient.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Runtime.InteropServices.JavaScript;


namespace Patient.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Administrator")]
    public class AppointmentController : Controller
    {
        private readonly VmedDbContext _context;
        public AppointmentController(VmedDbContext context)
        {
            _context = context;
        }

        // ================= SEARCH (GIỮ NGUYÊN) =================
        public IActionResult Index(string doctorName, DateTime? appointmentDate)
        {
            ViewBag.DoctorName = doctorName;
            ViewBag.AppointmentDate = appointmentDate?.ToString("yyyy-MM-dd");

            var query = _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Include(a => a.Service)
                .Include(a => a.TimeSlot)
                .AsQueryable();

            if (!string.IsNullOrEmpty(doctorName))
            {
                query = query.Where(a =>
                    a.Doctor.FirstName.Contains(doctorName) ||
                    a.Doctor.LastName.Contains(doctorName));
            }

            if (appointmentDate.HasValue)
            {
                query = query.Where(a => a.AppointmentDate == DateOnly.FromDateTime(appointmentDate.Value));
            }

            var appointments = query.OrderBy(a => a.AppointmentDate).ToList();
            return View(appointments);
        }

        // ================= ADD =================
        [HttpGet]
        public IActionResult AddAppointment()
        {
            LoadDropdowns();
            return View(new Appointment
            {
                AppointmentDate = DateOnly.FromDateTime(DateTime.Today),
                Status = "Pending"
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddAppointment(Appointment model)
        {
            // ❗ QUAN TRỌNG: bỏ validate navigation
            ModelState.Remove("Patient");
            ModelState.Remove("Doctor");
            ModelState.Remove("Service");
            ModelState.Remove("TimeSlot");

            if (!ModelState.IsValid)
            {
                LoadDropdowns();
                return View(model);
            }

            try
            {
                model.CreatedAt = DateTime.Now;
                model.UpdatedAt = DateTime.Now;
                model.Status = string.IsNullOrEmpty(model.Status) ? "Pending" : model.Status;

                _context.Appointments.Add(model);
                _context.SaveChanges();   // ✅ LƯU DB THẬT

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                LoadDropdowns();
                return View(model);
            }
        }

        // ================= EDIT =================
        [HttpGet]
        public IActionResult EditAppointment(int id)
        {
            var appointment = _context.Appointments
                .AsNoTracking()
                .FirstOrDefault(a => a.AppointmentId == id);

            if (appointment == null) return NotFound();

            LoadDropdowns();
            return View(appointment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditAppointment(Appointment model)
        {
            ModelState.Remove("Patient");
            ModelState.Remove("Doctor");
            ModelState.Remove("Service");
            ModelState.Remove("TimeSlot");

            if (!ModelState.IsValid)
            {
                LoadDropdowns();
                return View(model);
            }

            var appointment = _context.Appointments
                .FirstOrDefault(a => a.AppointmentId == model.AppointmentId);

            if (appointment == null) return NotFound();

            appointment.PatientId = model.PatientId;
            appointment.DoctorId = model.DoctorId;
            appointment.ServiceId = model.ServiceId;
            appointment.TimeSlotId = model.TimeSlotId;
            appointment.AppointmentDate = model.AppointmentDate;
            appointment.AppointmentTime = model.AppointmentTime;
            appointment.Title = model.Title;
            appointment.BookingCode = model.BookingCode;
            appointment.Notes = model.Notes;
            appointment.Status = model.Status;
            appointment.CancellationReason = model.CancellationReason;
            appointment.UpdatedAt = DateTime.Now;

            _context.SaveChanges();
            return RedirectToAction("Index");
        }


        // ================= DELETE =================
        public IActionResult Delete(int id)
        {
            var appointment = _context.Appointments.FirstOrDefault(a => a.AppointmentId == id);
            if (appointment != null)
            {
                _context.Appointments.Remove(appointment);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // ================= COMMON =================
        private void LoadDropdowns()
        {
            ViewBag.Patients = _context.Patients.ToList();
            ViewBag.Doctors = _context.Doctors.ToList();
            ViewBag.Services = _context.Services.ToList();
            ViewBag.TimeSlots = _context.TimeSlots.ToList();
        }
    }
}
