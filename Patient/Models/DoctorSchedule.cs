using System;
using System.Collections.Generic;

namespace Patient.Models;

public partial class DoctorSchedule
{
    public int ScheduleId { get; set; }

    public int DoctorId { get; set; }

    public int DayOfWeek { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public bool? IsClosed { get; set; }

    public int? SlotDurationMinutes { get; set; }

    public virtual Doctor Doctor { get; set; } = null!;
}
