namespace BikeShowroom.Models
{
    public class Cart
    {
        public int Id { get; set; }
        public int BikeId { get; set; }
        public string UserId { get; set; }
        public int Quantity { get; set; }

        public Bike Bike { get; set; }
    }
}
