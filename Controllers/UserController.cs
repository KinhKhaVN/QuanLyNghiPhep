using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using app.Models;

namespace app.Controllers;

public class UserController : Controller
{
  private readonly AppDbContext _context;

  public UserController(AppDbContext context)
  {
    _context = context;
  }

  [HttpGet("Users/Get")]
  public async Task<IActionResult> Get()
  {
    var users = await _context.User
      .Select(user => new UserModel
          {
            Id = user.Id,
            Name = user.Name,
            Department = user.Department,
            DaysCanLeave = user.DaysCanLeave,
            DaysHaveLeave = user.DaysHaveLeave
          })
      .ToListAsync();

    return Ok(users);  
  }

}
