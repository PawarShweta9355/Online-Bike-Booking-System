//namespace BikeShowroom.Data
//{
//    public class ApplicationDbContext
//    {
//    }
//}

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BikeShowroom.Models;
using OnlineBikeBooking.Data;


namespace BikeShowroom.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Bike> Bike { get; set; }
        public DbSet<User> LoginUsers { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Payment> Payments { get; set; }
       
        public DbSet<Registration> Registrations { get; set; }
        public DbSet<CustomerDetails> CustomerDetails { get; set; }

        public static implicit operator ApplicationDbContext(BikeShowroomContext v)
        {
            throw new NotImplementedException();
        }
    }
}