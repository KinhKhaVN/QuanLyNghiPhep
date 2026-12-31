using System.Diagnostics;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using app.Models;
using app.ViewModels;

namespace app.Controllers;

public class NghiPhepController : Controller
{
  private readonly AppDbContext _context;

  public NghiPhepController(AppDbContext context)
  {
    _context = context;
  }

  public async Task<IActionResult> Index()
  {
    var viewModels = new NghiPhepViewModel{
      Users = await _context.User.AsNoTracking().ToListAsync(),
      DuThao = await _context.NghiPhep.AsNoTracking().ToListAsync()
    };

    IQueryable<UserModel> query = _context.User;

    if (!_context.User.Any())
    {
      await Db.SeedDataAsync<UserModel>(_context);
    }

    var users = await query
      .AsNoTracking()
      .Select(user => new  UserModel{
          Id = user.Id,
          Name = user.Name
          })
    .ToListAsync();
    return View(viewModels);
  }

  [HttpPost]
  public async Task<IActionResult> CreateDuThao([FromBody] NghiPhepModel req)
  {
    var model = new NghiPhepModel
    {
      Name = req.Name.Trim(),
      DateCreated = DateTime.Now,
      UsersJoin = 0,
      State = 0
    };

    _context.Add(model);
    await _context.SaveChangesAsync();

    return Ok(new
        {
        Id = model.Id,
        Name = model.Name
        });
  }

  [HttpGet]
  public async Task<IActionResult> GetAll()
  {
    var models = await _context.NghiPhep
      .OrderByDescending(x => x.DateCreated)
      .ToListAsync();

    return Ok(models);
  }

  [HttpGet]
  public async Task<IActionResult> GetByState(int state)
  {
    var models = await _context.NghiPhep
      .AsNoTracking()
      .Where(np => np.State == state)
      .OrderByDescending(np => np.DateCreated)
      .Select(np => new NghiPhepModel
          {
          Id = np.Id,
          Name = np.Name,
          DateCreated = np.DateCreated,
          State = np.State,
          UsersJoin = np.ChiTietNghiPhep.Count()
          })
    .ToListAsync();

    return Ok(models);
  }

  [HttpPut]
  public async Task<IActionResult> TrinhDuThao([FromBody] JsonElement body)
  {
    if (!body.TryGetProperty("id", out var idProp) || !idProp.TryGetInt32(out int id))
    {
      return BadRequest(new { message = "Id không hợp lệ." });
    }

    var model = await _context.NghiPhep.FindAsync(id);
    if (model == null)
    {
      return NotFound(new { message = "Không tìm thấy dự thảo." });
    }
    // change state
    model.State = 1;
    // get UsersId and NumberOfDaysLeave in ChiTietNghiPhep
    var ctnp = await _context.ChiTietNghiPhep
      .Where(ctnp => ctnp.NghiPhepID == id)
      .Select(x => new ChiTietNghiPhepModel
          {
          UserId = x.UserId,
          NumberOfDaysLeave = x.NumberOfDaysLeave
          })
    .ToListAsync();

    var usersId = ctnp.Select(ctnp => ctnp.UserId).ToList();
    await using var transaction = await _context.Database.BeginTransactionAsync();
    try
    {
      // Cập nhật trực tiếp DaysHaveLeave của từng User bằng đúng NumberOfDaysLeave của người đó
      int updatedUsers = await _context.User
        .Where(user => _context.ChiTietNghiPhep.Any(ctnp => 
              ctnp.NghiPhepID == id  && 
              ctnp.UserId == user.Id && 
              ctnp.IsApplyToYearLeave == true
              ))
        .ExecuteUpdateAsync(updates => updates
            .SetProperty(
              user => user.DaysHaveLeave,
              user => user.DaysHaveLeave + (_context.ChiTietNghiPhep
                .Where(ctnp => ctnp.NghiPhepID == id && ctnp.UserId == user.Id)
                .Select(ctnp => ctnp.NumberOfDaysLeave ?? 0)
                .FirstOrDefault())
              )
            );

      await _context.ChiTietNghiPhep
        .Where(ctnp => ctnp.NghiPhepID == id)
        .ExecuteUpdateAsync(updates => updates
            .SetProperty(ctnp => ctnp.State, "Trinh du thao")
            .SetProperty(ctnp => ctnp.DaysRemain,
              ctnp => _context.User
              .Where(user => user.Id == ctnp.UserId)
              .Select(user => user.DaysCanLeave - user.DaysHaveLeave)
              .FirstOrDefault())
            );
      await transaction.CommitAsync();
      _context.SaveChanges();
      return Ok(new { id = model.Id, name = model.Name, state = model.State, updatedUsers});
    }
    catch
    {
      await transaction.RollbackAsync();
      throw;
    }

  }

  [HttpPut]
  public async Task<IActionResult> ThuHoiDuThao(int id)
  {
    var model = await _context.NghiPhep.FindAsync(id);
    if (model == null)
    {
      return NotFound(new { message = "Không tìm thấy dự thảo." });
    }

    model.State = 0;

    // get UsersId and NumberOfDaysLeave in ChiTietNghiPhep
    var ctnp = await _context.ChiTietNghiPhep
      .Where(ctnp => ctnp.NghiPhepID == id)
      .Select(x => new ChiTietNghiPhepModel
          {
          UserId = x.UserId,
          NumberOfDaysLeave = x.NumberOfDaysLeave
          })
    .ToListAsync();

    var usersId = ctnp.Select(ctnp => ctnp.UserId).ToList();

    await using var transaction = await _context.Database.BeginTransactionAsync();
    try
    {
      int updatedUsers = await _context.User
        .Where(user => _context.ChiTietNghiPhep.Any(ctnp => 
              ctnp.NghiPhepID == id  &&
              ctnp.UserId == user.Id &&
              ctnp.IsApplyToYearLeave == true
              ))
        .ExecuteUpdateAsync(updates => updates
            .SetProperty(
              user => user.DaysHaveLeave,
              user => user.DaysHaveLeave - (_context.ChiTietNghiPhep
                .Where(ctnp => ctnp.NghiPhepID == id && ctnp.UserId == user.Id)
                .Select(ctnp => ctnp.NumberOfDaysLeave ?? 0)
                .FirstOrDefault())
              )
            );

      await _context.ChiTietNghiPhep
        .Where(ctnp => ctnp.NghiPhepID == id)
        .ExecuteUpdateAsync(updates => updates
            .SetProperty(ctnp => ctnp.State, "Dang nghi phep")
            .SetProperty(ctnp => ctnp.DaysRemain,
              ctnp => _context.User
              .Where(user => user.Id == ctnp.UserId)
              .Select(user => user.DaysCanLeave + user.DaysHaveLeave)
              .FirstOrDefault())
            );
      await transaction.CommitAsync();
      _context.SaveChanges();
      return Ok(new { id = model.Id, name = model.Name, state = model.State, updatedUsers });
    }
    catch
    {
      await transaction.RollbackAsync();
      throw;
    }
  }

  [HttpDelete]
  public async Task<IActionResult> DeleteDuThao([FromBody] NghiPhepModel req)
  {
    var model = await _context.NghiPhep.FindAsync(req.Id);
    if (model == null)
    {
      return NotFound(new { message = "Không tìm thấy dự thảo." });
    }

    _context.NghiPhep.Remove(model);
    await _context.SaveChangesAsync();

    return Ok(new { message = $"da xoa thanh cong du thao: {model.Name}", id = model.Id, name = model.Name });
  }

  [HttpGet("/NghiPhep/ExportToExcel/{id}")]
  public async Task<IActionResult> ExportToExcel(int Id)
  {
    var ctnp = await _context.ChiTietNghiPhep
      .AsNoTracking()
      .Where(ctnp => ctnp.NghiPhepID == Id)
      .ToListAsync();

    byte[] file = Excel.Write(ctnp);
    string duThaoName = _context.NghiPhep
      .AsNoTracking()
      .Where(np => np.Id == Id)
      .Select(np => np.Name)
      .FirstOrDefault();

    string fn = $"{duThaoName}.xlsx";
    string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    return File(file, contentType, fn);
  }
}
