using System;
using System.Collections.Generic;

namespace Patient.Models;

public partial class Specialty
{
    public int SpecialtyId { get; set; }

    public string NameVi { get; set; } = null!;

    public string NameEn { get; set; } = null!;

    public string? Description { get; set; }

    public string? IconClass { get; set; }

    public string? ColorClass { get; set; }

    public bool IsPopular { get; set; }

    public int SortOrder { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();

    public virtual ICollection<Service> Services { get; set; } = new List<Service>();
}
