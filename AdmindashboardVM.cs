namespace BikeShowroom.Models
{
    public class AdminDashboardVM
    {
        public List<Bike> Bikes { get; set; }
        public List<CustomerDetails> Customers { get; set; }
        public List<Payment> Payments { get; set; }
    }
}