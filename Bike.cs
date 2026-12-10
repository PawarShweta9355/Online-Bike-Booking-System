//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;

//namespace BikeShowroom.Models
//{
//    [Table("Bike")]
//    public class Bike
//    {
//        public int Id { get; set; }

//        [Required]
//        public string Name { get; set; }
//        public string Type { get; set; }
//        public decimal PricePerDay { get; set; }
//        public string EngineCC { get; set; }
//        public string Mileage { get; set; }
//        public string ImageUrl { get; set; }

//        public string Image { get; set; }
//        public bool Available { get; set; }

//        [Column(TypeName = "decimal(18,2)")]
//        public decimal BookingAmount { get; set; }

//        public string Description { get; set; }

//        public string Category { get; set; }


//    }
//}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BikeShowroom.Models
{
    [Table("Bike")]
    public class Bike
    {
        [Key]
        public int BikeId { get; set; }

        public string? Name { get; set; }

        public string? Type { get; set; }

        //public decimal? PricePerDay { get; set; }

        public string? EngineCC { get; set; }

        public string? Mileage { get; set; }

        public string? Image { get; set; }

        public bool? Available { get; set; }
        public decimal? BookingAmount { get; set; }
        
        [Column(TypeName = "nvarchar(max)")]
        public string? Description { get; set; }

        public string? Engine { get; set; }

        public string? Power { get; set; }

        public string? Weight { get; set; }

        public string? Colour { get; set; }

        public int Price{ get; set; }

        [NotMapped]
        public IFormFile ImageFile { get; set; }
       




    }
}
