using System.ComponentModel.DataAnnotations;

namespace DriveNow.Models;

public class Car
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Please enter registration number")]
    [StringLength(20, MinimumLength = 5, ErrorMessage = "Registration number must be between 5 and 20 characters")]
    public string RegistrationNumber { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Make it required")]
    [StringLength(50, ErrorMessage = "Make must be between 5 and 50 characters")]
    public string Make { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Model is required")]
    [StringLength(20, MinimumLength = 5, ErrorMessage = "Model must be between 5 and 20 characters")]
    public string Model { get; set; } = string.Empty;

    [Range(1990, 2035, ErrorMessage = "Year must be between 1990 and 2035.")]
    public int Year { get; set; } = 2025;

    [Range(1, 100, ErrorMessage = "Daily rate must be between 1 and 100.")]
    public decimal DailyRate { get; set; } = 50;

    public bool Available { get; set; } = true;

    [Required(ErrorMessage = "Please enter the car number")]
    [StringLength(20, MinimumLength = 5, ErrorMessage = "Number must be between 5 and 20 characters")]
    public string FuelType { get; set; } = "Petrol";
}