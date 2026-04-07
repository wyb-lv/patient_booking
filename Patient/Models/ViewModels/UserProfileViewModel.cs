using System.ComponentModel.DataAnnotations;

namespace Patient.Models.ViewModels;

public class UserProfileViewModel
{
    public int PatientId { get; set; }
    
    [Required(ErrorMessage = "Vui lòng nhập họ")]
    [StringLength(50)]
    public string FirstName { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Vui lòng nhập tên")]
    [StringLength(50)]
    public string LastName { get; set; } = string.Empty;
    
    public string FullName => $"{FirstName} {LastName}";
    
    [Required(ErrorMessage = "Vui lòng nhập ngày sinh")]
    public DateOnly DateOfBirth { get; set; }
    
    [Required(ErrorMessage = "Vui lòng chọn giới tính")]
    public string Gender { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
    public string PhoneNumber { get; set; } = string.Empty;
    
    [StringLength(200)]
    public string? Address { get; set; }
    
    [StringLength(100)]
    public string? City { get; set; }
    
    [Phone]
    public string? EmergencyContact { get; set; }
    
    [StringLength(10)]
    public string? BloodType { get; set; }
    
    [StringLength(500)]
    public string? Allergies { get; set; }
    
    public string? ProfileImageUrl { get; set; }
    
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}

public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu hiện tại")]
    [DataType(DataType.Password)]
    public string CurrentPassword { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
    [DataType(DataType.Password)]
    public string NewPassword { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu mới")]
    [DataType(DataType.Password)]
    [Compare("NewPassword", ErrorMessage = "Mật khẩu xác nhận không khớp")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
