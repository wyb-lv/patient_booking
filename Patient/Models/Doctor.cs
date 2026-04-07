using System;
using System.Collections.Generic;

namespace Patient.Models;

public partial class Doctor
{
    public int DoctorId { get; set; }

    public string UserId { get; set; } = null!;

    public int SpecialtyId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? Email { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Qualification { get; set; }

    public int? YearsOfExperience { get; set; }

    public string? Description { get; set; }

    public string? ProfileImageUrl { get; set; }

    public bool? IsAvailable { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual ICollection<DoctorSchedule> DoctorSchedules { get; set; } = new List<DoctorSchedule>();

    public virtual Specialty Specialty { get; set; } = null!;

    public virtual ICollection<TimeSlot> TimeSlots { get; set; } = new List<TimeSlot>();

    public virtual AspNetUser User { get; set; } = null!;
}
