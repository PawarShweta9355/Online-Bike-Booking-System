using BikeShowroom.Data;
using Microsoft.AspNetCore.Mvc;

public class RegistrationController : Controller
{
    private readonly ApplicationDbContext _context;

    public RegistrationController(ApplicationDbContext context)
    {
        _context = context;
    }

    // FORM PAGE
    public IActionResult Create(int bikeId)
    {
        ViewBag.BikeId = bikeId;
        return View();
    }

    // SAVE DATA
    [HttpPost]
    public IActionResult Create(Registration reg)
    {
        reg.Date = DateTime.Now;

        if (reg.RegistrationType == "Showroom")
        {
            reg.Status = "Completed";
        }
        else
        {
            reg.Status = "Pending";
        }

        _context.Registrations.Add(reg);
        _context.SaveChanges();

        return RedirectToAction("Success");
    }

    public IActionResult Success()
    {
        return View();
    }

    // ADMIN VIEW
    public IActionResult AllRegistrations()
    {
        var data = _context.Registrations.ToList();
        return View(data);
    }


}