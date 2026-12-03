namespace DriveNow.Models;

public class Booking
{
    public int Id { get; set; }
    public int CarId { get; set; }
    public string CustomerName { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

}