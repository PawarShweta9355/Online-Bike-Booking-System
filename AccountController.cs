//using BikeShowroom.Data;
//using Microsoft.AspNetCore.Mvc;


//public class AccountController : Controller
//{
//    private readonly ApplicationDbContext _context;

//    public AccountController(ApplicationDbContext context)
//    {
//        _context = context;
//    }

//    // LOGIN PAGE
//    public IActionResult Login()
//    {
//        return View();
//    }

//    // SAVE LOGIN DATA
//    [HttpPost]
//    public IActionResult Login(User user)
//    {
//        if (ModelState.IsValid)
//        {
//            _context.Users.Add(user);
//            _context.SaveChanges();

//            return RedirectToAction("Index", "Home");
//        }

//        return View(user);
//    }

//    // ADMIN VIEW USERS
//    public IActionResult UsersList()
//    {
//        var users = _context.Users.ToList();
//        return View(users);
//    }
//}


using Microsoft.AspNetCore.Mvc;
using BikeShowroom.Models;
using BikeShowroom.Data;

namespace BikeShowroom.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET LOGIN PAGE
        public IActionResult Login()
        {
            return View();
        }

        // SAVE USER
        [HttpPost]
        public IActionResult Login(User user)
        {
            if (ModelState.IsValid)
            {
                _context.LoginUsers.Add(user);

                _context.SaveChanges();

                return RedirectToAction("Index", "Home");
            }

            return View();
        }
    }
}