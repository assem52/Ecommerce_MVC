using Ecommerce.Data;
using Ecommerce.Models;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Controllers;

public class UserController : Controller
{
    private readonly ApplicationDbContext _context;

    public UserController(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public IActionResult Register()
{
    return View();
}

[HttpPost]
public IActionResult Register(User user)
{
    if (ModelState.IsValid)
    {
        _context.Users.Add(user);
        _context.SaveChanges();
        return RedirectToAction("Login");
    }
    return View(user);
}

public IActionResult Login()
{
    return View();
}

[HttpPost]
public IActionResult Login(string userName, string password)
{
    var user = _context.Users.FirstOrDefault(u => u.UserName == userName && u.Password == password);
    if (user != null)
    {
        // Set authentication cookie/session here
        return RedirectToAction("Index", "Home");
    }
    ModelState.AddModelError("", "Invalid User Name Or Password.");
    return View();
}

public IActionResult Profile()
{
    // Show user profile (you'd normally get the current user from session/auth)
    return View();
}

public IActionResult Logout()
{
    // Clear authentication cookie/session here
    return RedirectToAction("Login");
}
}
