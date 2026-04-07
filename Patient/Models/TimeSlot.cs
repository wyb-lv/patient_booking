using System;
using System.Collections.Generic;

namespace Patient.Models;

public partial class TimeSlot
{
    public int TimeSlotId { get; set; }

    public int DoctorId { get; set; }

    public DateOnly SlotDate { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public bool? IsBooked { get; set; }

    public bool? IsBlocked { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual Doctor Doctor { get; set; } = null!;
}
