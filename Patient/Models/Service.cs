using System;
using System.Collections.Generic;

namespace Patient.Models;

public partial class Service
{
    public int ServiceId { get; set; }

    public int SpecialtyId { get; set; }

    public string NameVi { get; set; } = null!;

    public string NameEn { get; set; } = null!;

    public string? ServiceType { get; set; }

    public string? Description { get; set; }

    public decimal BaseFee { get; set; }

    public int? DurationMinutes { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual Specialty Specialty { get; set; } = null!;
}
