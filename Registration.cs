using System.ComponentModel.DataAnnotations;

public class Registration
{
    public int Id { get; set; }

    public int BikeId { get; set; }

    public string CustomerName { get; set; }

    public string Address { get; set; }

    public string Aadhaar { get; set; }

    public string RegistrationType { get; set; } // Showroom / Self

    public string Status { get; set; } // Pending / Completed

    public DateTime Date { get; set; }
    public string DeliveryStatus { get; set; }
}