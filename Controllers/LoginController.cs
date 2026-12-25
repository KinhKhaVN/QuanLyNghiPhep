using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using app.Models;

namespace app.Controllers;

public class LoginController : Controller
{
  private readonly AppDbContext _context;

  public LoginController(AppDbContext context)
  {
    _context = context;
  }

  [HttpGet]
  public IActionResult Index()
  {
    return View();
  }

  [HttpPost]
  public IActionResult Index([FromForm] AdminModel user)
  {
    if (!ModelState.IsValid)
    {
      return View(user);
    }

    var admin = _context.Admin.FirstOrDefault(ad => ad.Name == user.Name);

    if (admin == null)
    {
      ModelState.AddModelError("", $"Sai tên đăng nhập");
      return View(user);
    }

    if (admin.Password == user.Password)
    {
      TempData["Success"] = true;
      return View(user);
    }
    else
    {
      ModelState.AddModelError("", "Sai mật khẩu");
      return View(user);
    }
  }
}

