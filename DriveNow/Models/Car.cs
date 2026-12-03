namespace DriveNow.Models;

public class Car
{
    public int Id { get; set; }
    public string RegistrationNumber { get; set; }
    public string Make { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    public decimal DailyRate { get; set; }
    public bool Available { get; set; }
    public string FuelType { get; set; }

}