using System;
using System.Collections.Generic;

namespace Patient.Models;

public partial class Appointment
{
    public int AppointmentId { get; set; }

    public int PatientId { get; set; }

    public int DoctorId { get; set; }

    public int? ServiceId { get; set; }

    public int? TimeSlotId { get; set; }

    public string? BookingCode { get; set; }

    public string? Title { get; set; }

    public DateOnly AppointmentDate { get; set; }

    public TimeOnly AppointmentTime { get; set; }

    public string? Status { get; set; }

    public string? Notes { get; set; }

    public string? CancellationReason { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Doctor Doctor { get; set; } = null!;

    public virtual Patient Patient { get; set; } = null!;

    public virtual Service? Service { get; set; }

    public virtual TimeSlot? TimeSlot { get; set; }
}
