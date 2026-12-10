using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BikeShowroom.Models
{
    public class CustomerDetails
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int BikeId { get; set; }

        public string? CustomerName { get; set; }

        public string? Mobile { get; set; }

        public string? Address { get; set; }

        public string? AadhaarNo { get; set; }

        public string? PanNo { get; set; }

        public string? BankName { get; set; }

        public string? AccountNumber { get; set; }

        public string? IFSCCode { get; set; }

        public string? RCNumber { get; set; }

        public string? DeliveryStatus { get; set; }

        public DateTime? PurchaseDate { get; set; }

        // IMAGE PATHS
        public string? AadhaarImage { get; set; }

        public string? PanImage { get; set; }

        public string? PassbookImage { get; set; }

        // FILES
        [NotMapped]
        public IFormFile? AadhaarFile { get; set; }

        [NotMapped]
        public IFormFile? PanFile { get; set; }

        [NotMapped]
        public IFormFile? PassbookFile { get; set; }

    }
}