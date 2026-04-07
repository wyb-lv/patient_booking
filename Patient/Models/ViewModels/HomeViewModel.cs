namespace Patient.Models.ViewModels;

public class HomeViewModel
{
    public List<SpecialtyViewModel> PopularSpecialties { get; set; } = new();
    public List<DoctorViewModel> TopDoctors { get; set; } = new();
    public string? SearchQuery { get; set; }
}
