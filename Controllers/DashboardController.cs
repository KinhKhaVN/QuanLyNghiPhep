using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using app.Models;
using app.utility;

namespace app.Controllers;

public class DashboardController : Controller
{
  private readonly AppDbContext _context;
  public DataTable dt = new DataTable();

  public DashboardController(AppDbContext context)
  {
    _context = context;
  }

  public IActionResult Index()
  {
    dt = Excel.Read(Db.path);
    return View(dt);
  }

}
