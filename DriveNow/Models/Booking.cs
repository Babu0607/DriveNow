using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DriveNow.Models;

public class Booking : IValidatableObject
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a vehicle.")]
    [JsonPropertyName("carId")]
    public int CarId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "A location must be selected.")]
    [JsonPropertyName("locationId")]
    public int LocationId { get; set; }

    [Required(ErrorMessage = "Customer name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Customer name must be between 2 and 100 characters.")]
    [JsonPropertyName("customerName")]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Start date is required.")]
    [JsonPropertyName("PickupDate")]
    public DateTime StartDate { get; set; } = DateTime.Today.AddDays(1);

    [Required(ErrorMessage = "End date is required.")]
    [JsonPropertyName("ReturnDate")]
    public DateTime EndDate { get; set; } = DateTime.Today.AddDays(2);

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartDate.Date < DateTime.Today)
        {
            yield return new ValidationResult(
                "Start date cannot be in the past.",
                new[] { nameof(StartDate) });
        }

        if (EndDate.Date <= StartDate.Date)
        {
            yield return new ValidationResult(
                "End date must be after the start date.",
                new[] { nameof(EndDate) });
        }
    }
}