using System;
using System.ComponentModel.DataAnnotations;

namespace BikeShowroom.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }
        //public int Id { get; set; }

        public string? FullName { get; set; }

        public string? Mobile { get; set; }
        public string? Email { get; set; }

        public string? Address { get; set; }

        public string? PaymentMethod { get; set; }

        public string? BikeName { get; set; }
        public string? BankName { get; set; }

        public int BikeId { get; set; }

        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; }

        public string? EMIOption { get; set; }

        public int? EMIMonths { get; set; }
       public decimal? MonthlyAmount { get; set; }
        public decimal DownPayment { get; set; }
        public decimal RemainingAmount { get; set; }
        


    }
}