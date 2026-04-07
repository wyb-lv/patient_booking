namespace Patient.Models.ViewModels;

public class DoctorViewModel
{
    public int DoctorId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string SpecialtyName { get; set; } = string.Empty;
    public string SpecialtyNameEn { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public int? YearsOfExperience { get; set; }
    public string? ProfileImageUrl { get; set; }
    public bool? IsAvailable { get; set; }
    public string Qualification { get; set; } = string.Empty;
    public string? Description { get; set; }
    
    // For doctor info page
    public List<DoctorScheduleViewModel>? WorkingHours { get; set; }
    public List<ReviewViewModel>? Reviews { get; set; }
}

public class DoctorScheduleViewModel
{
    public string DayName { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public bool? IsClosed { get; set; }
}

public class ReviewViewModel
{
    public int ReviewId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime ReviewDate { get; set; }
}
