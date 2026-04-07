using System.ComponentModel.DataAnnotations;

namespace Patient.Models.ViewModels;

public class AppointmentViewModel
{
    public int AppointmentId { get; set; }
    public string BookingCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public string SpecialtyName { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
    public DateOnly AppointmentDate { get; set; }
    public TimeOnly AppointmentTime { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string? CancellationReason { get; set; }
    public DateTime? CreatedAt { get; set; }

    // Additional details for Details view
    public string? DoctorEmail { get; set; }
    public string? DoctorPhone { get; set; }
    public string? DoctorProfileImage { get; set; }
    public string? ServiceDescription { get; set; }
    public decimal? ServicePrice { get; set; }
    public int? ServiceDuration { get; set; }
    public string? PatientName { get; set; }
    public string? PatientEmail { get; set; }
    public string? PatientPhone { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Additional display properties
    public string StatusBadgeClass => Status switch
    {
        "Pending" => "bg-warning text-dark",
        "Confirmed" => "bg-info text-white",
        "Completed" => "bg-success text-white",
        "Cancelled" => "bg-danger text-white",
        _ => "bg-secondary text-white"
    };

    public string StatusIcon => Status switch
    {
        "Pending" => "bi-clock-history",
        "Confirmed" => "bi-check-circle",
        "Completed" => "bi-check-circle-fill",
        "Cancelled" => "bi-x-circle",
        _ => "bi-question-circle"
    };

    public string FormattedDate => AppointmentDate.ToString("dd MMM yyyy");
    public string FormattedTime => AppointmentTime.ToString("HH:mm");
    public string FormattedDateTime => $"{FormattedDate} at {FormattedTime}";
    public string FormattedCreatedAt => CreatedAt?.ToString("dd MMM yyyy HH:mm") ?? "";
    public string FormattedUpdatedAt => UpdatedAt?.ToString("dd MMM yyyy HH:mm") ?? "";
    public string FormattedPrice => ServicePrice.HasValue ? $"{ServicePrice.Value:N0} VNĐ" : "N/A";
}

public class CreateAppointmentViewModel
{
    [Required(ErrorMessage = "Vui lòng chọn bác sĩ")]
    public int DoctorId { get; set; }
    
    [Required(ErrorMessage = "Vui lòng chọn dịch vụ")]
    public int ServiceId { get; set; }
    
    public int? TimeSlotId { get; set; }
    
    [Required(ErrorMessage = "Vui lòng nhập tiêu đề")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Vui lòng chọn ngày")]
    public DateOnly AppointmentDate { get; set; }
    
    [Required(ErrorMessage = "Vui lòng chọn giờ")]
    public TimeOnly AppointmentTime { get; set; }
    
    [StringLength(500)]
    public string? Notes { get; set; }
}
