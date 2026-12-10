using Microsoft.AspNetCore.Mvc;
using BikeShowroom.Data;
using System.Linq;

public class CartController : Controller
{
    private readonly ApplicationDbContext _context;

    public CartController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Add(int id)
    {
        var bike = _context.Bike.Find(id);
        HttpContext.Session.SetString("cart", id.ToString());
        return RedirectToAction("Index");
    }

    public IActionResult Index()
    {
        var cartId = HttpContext.Session.GetString("cart");

        if (cartId == null)
            return View();

        var bike = _context.Bike.Find(int.Parse(cartId));

        return View(new List<BikeShowroom.Models.Bike> { bike });
    }

    public IActionResult AddToCart(int id)
    {
        var bike = _context.Bike.FirstOrDefault(b => b.BikeId == id);

        if (bike == null)
        {
            return NotFound();
        }

        // Temporary cart (Session nahi tar simple View)
        return View(bike);
    }
}