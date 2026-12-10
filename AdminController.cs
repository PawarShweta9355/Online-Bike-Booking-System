//using Microsoft.AspNetCore.Mvc;

//namespace BikeShowroom.Controllers
//{
//    public class AdminController : Controller
//    {
//        public IActionResult Index()
//        {
//            return View();
//        }
//    }
//}
using Microsoft.AspNetCore.Mvc;
using BikeShowroom.Data;
using BikeShowroom.Models;
using Microsoft.AspNetCore.Authorization;

//[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;

    public AdminController(ApplicationDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    //public IActionResult Index()
    //{
    //    var bikes = _context.Bike.ToList();
    //    return View(bikes);
    //}

    public IActionResult Index()
    {
        if (HttpContext.Session.GetString("Admin") != "true")
        {
            return RedirectToAction("Login", "Home");
        }
        var vm = new AdminDashboardVM
        {
            Bikes = _context.Bike.ToList(),
            Customers = _context.CustomerDetails.ToList(),
            Payments = _context.Payments.ToList()
        };

        return View(vm);
    }


    


    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Bike bike, IFormFile ImageFile)
    {
        if (ImageFile != null)
        {
            string folder = Path.Combine(_env.WebRootPath, "images");
            string path = Path.Combine(folder, ImageFile.FileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                ImageFile.CopyTo(stream);
            }

            bike.Image = "/images/" + ImageFile.FileName;
        }

        _context.Bike.Add(bike);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }

    public IActionResult Edit(int id)
    {
        var bike = _context.Bike.Find(id);
        return View(bike);
    }

    [HttpPost]
    public IActionResult Edit(Bike bike, IFormFile imageFile)
    {
        var oldBike = _context.Bike.Find(bike.BikeId);

        if (oldBike == null)
        {
            return NotFound();
        }

        oldBike.Name = bike.Name;
        oldBike.Type = bike.Type;
        oldBike.EngineCC = bike.EngineCC;
        oldBike.Mileage = bike.Mileage;
        oldBike.Price = bike.Price;
        oldBike.Description = bike.Description;
        oldBike.Colour = bike.Colour;

        // IMAGE UPDATE
        if (imageFile != null)
        {
            string folder = Path.Combine(_env.WebRootPath, "images");

            string fileName = Guid.NewGuid().ToString()
                              + Path.GetExtension(imageFile.FileName);

            string path = Path.Combine(folder, fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                imageFile.CopyTo(stream);
            }

            oldBike.Image = "/images/" + fileName;
        }

        _context.SaveChanges();

        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        var bike = _context.Bike.Find(id);
        _context.Bike.Remove(bike);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Orders()
    {
        var orders = _context.Orders.ToList();
        return View(orders);
    }

    // CUSTOMER DETAILS
    [HttpGet]
    public IActionResult CustomerList()
    {
        if (HttpContext.Session.GetString("Admin") != "true")
        {
            return RedirectToAction("Login", "Home");
        }
        var data = _context.CustomerDetails.ToList();
        return View(data);
    }



    // PAYMENT HISTORY
    public IActionResult PaymentHistory()
    {
        var payments = _context.Payments
                              .OrderByDescending(x => x.PaymentDate)
                              .ToList();

        return View(payments);
    }
}