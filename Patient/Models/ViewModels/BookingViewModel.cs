using System.ComponentModel.DataAnnotations;

namespace Patient.Models.ViewModels;

public class BookingViewModel
{
    // Step 1: Specialty selection
    public int? SelectedSpecialtyId { get; set; }
    public List<SpecialtyViewModel>? Specialties { get; set; }
    
    // Step 2: Doctor selection  
    public int? SelectedDoctorId { get; set; }
    public List<DoctorViewModel>? Doctors { get; set; }
    
    // Step 3: Date and time selection
    public DateOnly? SelectedDate { get; set; }
    public int? SelectedTimeSlotId { get; set; }
    public List<TimeSlotViewModel>? AvailableTimeSlots { get; set; }
    
    // Step 4: Service and details
    [Required(ErrorMessage = "Vui lòng chọn dịch vụ")]
    public int ServiceId { get; set; }
    public List<ServiceViewModel>? Services { get; set; }
    
    [Required(ErrorMessage = "Vui lòng nhập tiêu đề")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? Notes { get; set; }
    
    // Navigation
    public int CurrentStep { get; set; } = 1;
}

public class SpecialtyViewModel
{
    public int SpecialtyId { get; set; }
    public string NameVi { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? IconClass { get; set; }
    public string? ColorClass { get; set; }
    public bool IsPopular { get; set; }
    public int DoctorCount { get; set; }
}

public class ServiceViewModel
{
    public int ServiceId { get; set; }
    public string NameVi { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal? Price { get; set; }  // Maps to BaseFee in database
    public int Duration { get; set; }    // Duration in minutes
}


public class TimeSlotViewModel
{
    public int TimeSlotId { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public bool IsAvailable { get; set; }
    public string FormattedTime => $"{StartTime:HH:mm} - {EndTime:HH:mm}";
}
