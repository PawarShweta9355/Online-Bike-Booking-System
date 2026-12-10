using System.Diagnostics;
using BikeShowroom.Data;
using BikeShowroom.Models;
using Microsoft.AspNetCore.Mvc;
using OnlineBikeBooking.Data;


namespace BikeShowroom.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        //private readonly BikeShowroomContext _context; // Add the DbContext field  
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult Motorcycle()
        {
            var bikes = _context.Bike // Use the injected DbContext  
                .Where(b => b.Type == "Motorcycle")
                .ToList();

            ViewBag.Bikes = bikes;

            return View(bikes);
        }
           

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (username == "Shweta Pawar" && password == "Shweta9355")
            {
                HttpContext.Session.SetString("Admin", "true");
                return RedirectToAction("Index", "Admin");
            }
            else
            {
                ViewBag.Error = "Invalid Login";
                return View();
            }



           
        }
        public IActionResult Admin()
        {
            if (HttpContext.Session.GetString("Admin") != "true")
            {
                return RedirectToAction("Login");
            }

            var bikes = _context.Bike.ToList();

            return View(bikes);
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult PlaceOrder(Order order)
        {
            order.OrderDate = DateTime.Now;

            _context.Orders.Add(order);

            _context.SaveChanges();

            return RedirectToAction("OrderSuccess");
        }


    }
}


