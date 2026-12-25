using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using app.Models;
using app.utility;

namespace app.Controllers;

public class DataController : Controller
{
  private readonly AppDbContext _context;

  public DataController(AppDbContext context)
  {
    _context = context;
  }

  public async Task<IActionResult> Index()
  {
    IQueryable<UserModel> query = _context.User;

    if (!_context.User.Any())
    {
      await Db.SeedDataAsync<UserModel>(_context);
    }

    var users = await query
      .AsNoTracking()
      .OrderBy(user => user.DateJoin)
      .ToListAsync();

    return View(users);
  }

}
