using System.ComponentModel.DataAnnotations;

namespace BikeShowroom.Models
{ 


public class User
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; }

    [Required]
    public string Email { get; set; }
    public string Contact { get; set; }

    [Required]
    public string Password { get; set; }
}
}