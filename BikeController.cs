


using Microsoft.AspNetCore.Mvc;
using BikeShowroom.Data;
using System.Linq;
using Microsoft.AspNetCore.Identity;
using BikeShowroom.Models;
using BikeShowroom.Controllers;
using OnlineBikeBooking.Data;
using Newtonsoft.Json;
using System.IO;
using Razorpay.Api;
using Microsoft.Extensions.Configuration;


namespace BikeShowroom.Controllers
{
    //public class AdminController : Controller
    //{
    //    private readonly ApplicationDbContext _context;
    //    public AdminController(ApplicationDbContext context)
    //    {
    //        _context = context;
    //    }


    public class BikeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;

        public BikeController(ApplicationDbContext context, UserManager<IdentityUser> userManager, IWebHostEnvironment env,
            IConfiguration configuration)
        {
            _context = context;
            _userManager = userManager;
            _env = env;
            _configuration = configuration;
        }

        // Show all bikes
        public IActionResult Index()
        {
            var bikes = _context.Bike.ToList();
            return View(bikes);
        }

        // ================= ADD BIKE =================
        public IActionResult Create()
        {
            return View();
        }

        //[HttpPost]
        //public IActionResult Create(Bike bike)
        //{
        //    _context.Bike.Add(bike);
        //    _context.SaveChanges();
        //    return RedirectToAction("Admin", "Home");
        //}


        [HttpPost]
        public IActionResult Create(Bike bike)
        {
            if (bike.ImageFile != null)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(bike.ImageFile.FileName);

                string path = Path.Combine(_env.WebRootPath, "images", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    bike.ImageFile.CopyTo(stream);
                }

                bike.Image = "/images/" + fileName;
            }

            _context.Bike.Add(bike);
            _context.SaveChanges();

            return RedirectToAction("Admin", "Home");
        }




        // ================= EDIT BIKE =================
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var bike = _context.Bike.Find(id);

            if (bike == null)
            {
                return NotFound();
            }

            return View(bike);
        }

        [HttpPost]
        public IActionResult Edit(Bike bike, IFormFile imageFile)
        {
            if (imageFile != null && imageFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(_env.WebRootPath, "images");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);

                string filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    imageFile.CopyTo(stream);
                }

                bike.Image = "/images/" + fileName;
            }

            _context.Bike.Update(bike);
            _context.SaveChanges();

            return RedirectToAction("Admin", "Home");
        }

        // ================= DELETE BIKE =================
        public IActionResult Delete(int id)
        {
            var bike = _context.Bike.Find(id);

            if (bike == null)
            {
                return NotFound();
            }

            _context.Bike.Remove(bike);

            _context.SaveChanges();

            return RedirectToAction("Admin", "Home");
        }

        public IActionResult Motorcycles()
        {
            var bikes = _context.Bike
                                .Where(b => b.Type == "Motorcycle")
                                .ToList();

            return View(bikes);
        }

        public IActionResult Details(int id)
        {
            var bike = _context.Bike.FirstOrDefault(x => x.BikeId == id);

            if (bike == null)
            {
                return NotFound();
            }

            return View(bike);
        }


        [HttpGet]
        public IActionResult Payment(int id)
        {
            var bike = _context.Bike
                .FirstOrDefault(b => b.BikeId == id);

            if (bike == null)
            {
                return RedirectToAction("Index");
            }

            return View(bike);
        }

        [HttpPost]
        public IActionResult Payment(BikeShowroom.Models.Payment model)
        {
            string key = _configuration["Razorpay:Key"];
            string secret = _configuration["Razorpay:Secret"];

            RazorpayClient client =
                new RazorpayClient(key, secret);

            Dictionary<string, object> options =
                new Dictionary<string, object>();

            options.Add("amount", model.Amount * 100);
            options.Add("currency", "INR");
            options.Add("receipt", "order_rcptid_11");

            Razorpay.Api.Order order = client.Order.Create(options);

            // SAVE PAYMENT DETAILS
            model.PaymentDate = DateTime.Now;

            model.RemainingAmount =
                model.Amount - model.DownPayment;

            if (model.EMIOption == "EMI" && model.EMIMonths > 0)
            {
                model.MonthlyAmount =
                    model.RemainingAmount / model.EMIMonths;
            }
            else
            {
                model.MonthlyAmount = 0;
            }

            _context.Payments.Add(model);

            _context.SaveChanges();

            ViewBag.OrderId = order["id"].ToString();
            ViewBag.RazorpayKey = key;

            return View("RazorpayPayment", model);
        }
        [HttpPost]
        //public IActionResult PaymentSuccess(int bikeId)
        //{
        //    var bike = _context.Bike.FirstOrDefault(b => b.BikeId == bikeId);

        //    if (bike == null)
        //    {
        //        return RedirectToAction("Index");
        //    }


        //    return View(bike);
        //}

        public IActionResult Services()
        {
            return View();
        }

        //[HttpPost]
        //public IActionResult ProcessPayment(Payment payment)
        //{
        //    payment.PaymentDate = DateTime.Now;

        //    _context.Payments.Add(payment);
        //    _context.SaveChanges();

        //    //return RedirectToAction("PaymentSuccess");
        //    //    return RedirectToAction("Create", "Registration", new { bikeId = payment.BikeId });
        //    return RedirectToAction("PaymentSuccess", new { id = payment.BikeId });
        //}

        [HttpPost]
        public IActionResult PaymentSuccess(string paymentId)
        {
            ViewBag.PaymentId = paymentId;

            return View();
        }

        public IActionResult PaymentHistory()
        {
            var data = _context.Payments.OrderByDescending(x => x.PaymentDate).ToList();
            return View(data);
        }

        public IActionResult AddToCart(int id)
        {
            var bike = _context.Bike.FirstOrDefault(b => b.BikeId == id);

            if (bike == null)
                return NotFound();

            // Get cart from session
            List<Bike> cart;

            var sessionData = HttpContext.Session.GetString("Cart");

            if (sessionData != null)
            {
                cart = JsonConvert.DeserializeObject<List<Bike>>(sessionData);
            }
            else
            {
                cart = new List<Bike>();
            }

            // Add bike
            cart.Add(bike);

            // Save back to session
            HttpContext.Session.SetString("Cart", JsonConvert.SerializeObject(cart));

            return RedirectToAction("MyCart");
        }

        public IActionResult MyCart()
        {
            var sessionData = HttpContext.Session.GetString("Cart");

            if (sessionData == null)
            {
                return View(new List<Bike>());
            }

            var cart = JsonConvert.DeserializeObject<List<Bike>>(sessionData);

            return View(cart);
        }

        public IActionResult RemoveFromCart(int id)
        {
            var sessionData = HttpContext.Session.GetString("Cart");

            if (sessionData != null)
            {
                var cart = JsonConvert.DeserializeObject<List<Bike>>(sessionData);

                var item = cart.FirstOrDefault(x => x.BikeId == id);

                if (item != null)
                {
                    cart.Remove(item);
                }

                HttpContext.Session.SetString("Cart", JsonConvert.SerializeObject(cart));
            }

            return RedirectToAction("MyCart");
        }

        public IActionResult Scooters()
        {
            var scooters = _context.Bike.Where(b => b.Type == "Scooter").ToList();
            return View(scooters);
        }
        [HttpGet]
        public IActionResult CustomerForm(int id)
        {
            var bike = _context.Bike.FirstOrDefault(x => x.BikeId == id);

            if (bike == null)
            {
                return RedirectToAction("Index");
            }
            CustomerDetails model = new CustomerDetails();

            model.BikeId = bike.BikeId;

            ViewBag.Bike = bike;

            return View(model);
        }

        [HttpPost]
        public IActionResult CustomerForm(CustomerDetails model)
        {
            model.Id = 0;
            model.PurchaseDate = DateTime.Now;
            string folder = Path.Combine(_env.WebRootPath, "documents");

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            // Aadhaar Upload
            if (model.AadhaarFile != null)
            {
                string fileName = Guid.NewGuid().ToString()
                    + Path.GetExtension(model.AadhaarFile.FileName);

                string path = Path.Combine(folder, fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    model.AadhaarFile.CopyTo(stream);
                }

                model.AadhaarImage = "/documents/" + fileName;
            }

            // PAN Upload
            if (model.PanFile != null)
            {
                string fileName = Guid.NewGuid().ToString()
                    + Path.GetExtension(model.PanFile.FileName);

                string path = Path.Combine(folder, fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    model.PanFile.CopyTo(stream);
                }

                model.PanImage = "/documents/" + fileName;
            }

            // Passbook Upload
            if (model.PassbookFile != null)
            {
                string fileName = Guid.NewGuid().ToString()
                    + Path.GetExtension(model.PassbookFile.FileName);

                string path = Path.Combine(folder, fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    model.PassbookFile.CopyTo(stream);
                }

                model.PassbookImage = "/documents/" + fileName;
            }

            _context.CustomerDetails.Add(model);

            _context.SaveChanges();

            // DIRECT PAYMENT PAGE
            return RedirectToAction("Payment", new { id = model.BikeId });
        }

        public IActionResult CustomerList()
        {
            var data = _context.CustomerDetails.ToList();

            return View(data);
        }

        public IActionResult Search(string search)
        {
            var bikes = _context.Bike
                .Where(b =>
                    b.Name.Contains(search) ||
                    b.Type.Contains(search))
                .ToList();
            if (bikes.Count == 0)
            {
                ViewBag.Message = "Bike Not Available";
            }

            return View("Motorcycles", bikes);
        }


    }

}


