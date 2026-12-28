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
      .Include(user => user.ChiTietNghiPhep)
      .ToListAsync();

    return View(users);
  }

  [HttpPut("/Data/UpdateDaysCanLeaveToLatest")]
  public async Task<IActionResult> UpdateDaysCanLeaveToLatest()
  {
    int rowUpdated = await _context.User
      .ExecuteUpdateAsync(updates => updates
          .SetProperty(user => user.DaysCanLeave, Db.GetTheLatestDaysCanLeave())
          );

    return Ok(new{message = "Update thanh cong", rowUpdated});
  }

}
