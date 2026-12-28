using System.Diagnostics;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using app.Models;
using app.ViewModels;

namespace app.Controllers;

public class ChiTietNghiPhepDTO
{
  public List<string> UsersId {get; set;}
  public List<int> NghiPhepId {get; set;}
}

public class NullableFieldDTO
{
    public List<string> UsersId { get; set; } = new();
    public int NghiPhepId { get; set; }
    
    // Hứng object "formData" lồng bên trong JSON
    public FormDataDTO? FormData { get; set; } 
}

public class FormDataDTO
{
    public string? Reason { get; set; }
    public DateTime? DateStartLeaving { get; set; }
    public int? NumberOfDaysLeave { get; set; }
    public bool? IsApplyToYearLeave { get; set; }
}


public class ChiTietNghiPhepController : Controller
{
  private readonly AppDbContext _context;

  public ChiTietNghiPhepController(AppDbContext context)
  {
    _context = context;
  }

  [HttpPost]
  public async Task<IActionResult> Add([FromBody] ChiTietNghiPhepDTO req)
  {
    var usersId = req.UsersId;
    var nghiPhepId = req.NghiPhepId;
    List<UserModel> users = new List<UserModel>();
    List<ChiTietNghiPhepModel> ListChiTietNghiPhep = new List<ChiTietNghiPhepModel>();

    users = await _context.User
      .Where(u => usersId.Contains(u.Id))
      .ToListAsync();

    foreach (var user in users)
    {
      foreach (var npId in nghiPhepId)
      {
        var chiTietNghiPhep = new ChiTietNghiPhepModel
        {
          UserId          = user.Id,
          NghiPhepID      = npId,
          UserName        = user.Name,
          PlaceOfOrigin   = user.PlaceOfOrigin,
          Rank            = user.Rank,
          Role            = user.Role,
          Department      = user.Department,
          PlaceToLeave    = user.PlaceOfResidence,
          DaysRemain      = user.DaysCanLeave - user.DaysHaveLeave,
          State           = "Dang nghi phep"
        };
        ListChiTietNghiPhep.Add(chiTietNghiPhep);
      }
    }

    await _context.ChiTietNghiPhep.AddRangeAsync(ListChiTietNghiPhep);
    await _context.SaveChangesAsync();

    var res = ListChiTietNghiPhep.Select(x => new
        {
        x.UserId,
        x.NghiPhepID,
        x.UserName,
        x.PlaceOfOrigin,
        x.Rank,
        x.Role,
        x.PlaceToLeave,
        x.Department,
        x.Reason,
        x.DateStartLeaving,
        x.NumberOfDaysLeave,
        x.DaysRemain,
        x.State
        });

    return Ok(new {message = "server tra ve du lieu thanh cong", res});
  }

  [HttpGet]
  public async Task<IActionResult> GetById(int id)
  {
    var ChiTietNghiPhep = await _context.ChiTietNghiPhep
      .Where(ctnp => ctnp.NghiPhepID == id)
      .ToListAsync();

    var res = ChiTietNghiPhep.Select(x => new
        {
        x.UserId,
        x.UserName,
        x.PlaceOfOrigin,
        x.Rank,
        x.Role,
        x.PlaceToLeave,
        x.Department,
        x.Reason,
        x.DateStartLeaving,
        x.NumberOfDaysLeave,
        x.DaysRemain,
        });
    return Ok(new {message = "server tra ve chi tiet nghi phep thanh cong", res});
  }

  [HttpGet]
  public async Task<IActionResult> GetByIdForAdjust(int id)
  {
    var ChiTietNghiPhep = await _context.ChiTietNghiPhep
      .Where(ctnp => ctnp.NghiPhepID == id)
      .ToListAsync();

    var res = ChiTietNghiPhep.Select(x => new
        {
        x.UserId,
        x.UserName,
        x.Reason,
        x.DateStartLeaving,
        x.NumberOfDaysLeave,
        x.DaysRemain,
        });
    return Ok(new {message = "server tra ve chi tiet nghi phep thanh cong", res});
  }


  [HttpDelete]
  public async Task<IActionResult> DeleteById([FromBody] ChiTietNghiPhepModel req)
  {
    var user = await _context.ChiTietNghiPhep
      .FirstOrDefaultAsync(x => 
          x.UserId      == req.UserId && 
          x.NghiPhepID  == req.NghiPhepID);

    _context.ChiTietNghiPhep.Remove(user);
    await _context.SaveChangesAsync();

    return Ok(new {message = $"server da xoa {user.UserName} thanh cong", user});
  }

  [HttpPut]
  public async Task<IActionResult> UpdateNullableField([FromBody] NullableFieldDTO req)
  {
    if (req.UsersId == null || !req.UsersId.Any())
    {
        return BadRequest("Chưa chọn nhân sự nào.");
    }

    List<string> usersId = req.UsersId;
    int nghiPhepId = req.NghiPhepId;
    string? reason = req.FormData.Reason;
    DateTime? dateStartLeaving = req.FormData.DateStartLeaving;
    int? numberOfDaysLeave = req.FormData.NumberOfDaysLeave;
    bool? isApplyToYearLeave = req.FormData.IsApplyToYearLeave;

    int updatedRows = await _context.ChiTietNghiPhep
        .Where(ctnp => usersId.Contains(ctnp.UserId) && 
                       ctnp.NghiPhepID == nghiPhepId)
        .ExecuteUpdateAsync(updates => updates
            .SetProperty(ctnp => ctnp.Reason, reason)
            .SetProperty(ctnp => ctnp.DateStartLeaving, dateStartLeaving)
            .SetProperty(ctnp => ctnp.NumberOfDaysLeave, numberOfDaysLeave)
            .SetProperty(ctnp => ctnp.IsApplyToYearLeave, isApplyToYearLeave)
        );

    return Ok(new { message = "Cập nhật thành công", updatedRows});
  }

  [HttpPut]
  public async Task<IActionResult> MoveTo([FromBody] ChiTietNghiPhepModel req, int destNghiPhepId)
  {
    bool alreadyExists = await _context.ChiTietNghiPhep
      .AnyAsync(x => x.UserId == req.UserId && x.NghiPhepID == destNghiPhepId);

    if (alreadyExists)
    {
      return StatusCode(StatusCodes.Status409Conflict, new { message = "Duplicate User!" });
    }

    await _context.ChiTietNghiPhep
      .Where(x => x.UserId == req.UserId && 
          x.NghiPhepID == req.NghiPhepID)
      .ExecuteUpdateAsync(s => s
          .SetProperty(x => x.NghiPhepID, destNghiPhepId));

    var ctnp =  _context.ChiTietNghiPhep.AsNoTracking();

    int currentUsersJoin = ctnp.Where(x => x.NghiPhepID == req.NghiPhepID).Count();
    int destUsersJoin = ctnp.Where(x => x.NghiPhepID == destNghiPhepId).Count();

    return Ok(new 
        {
          message = $"server da chuyen sang du thao moi",
          currentUsersJoin,
          destUsersJoin
        });
  }

}
