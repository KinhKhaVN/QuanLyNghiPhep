using MiniExcelLibs.Attributes;

namespace app.Models;

public class UserModel
{
  [Key]
  [StringLength(7)]
  [Display(Name = "Số hiệu CAND")]
  [ExcelColumn(Name = "Id")]
  public  string Id { get; set; }

  [Display(Name = "Họ và tên")]
  [ExcelColumn(Name = "Họ và tên")]
  public  string Name { get; set; }

  [Display(Name = "Ngày sinh")]
  [ExcelColumn(Name = "Ngày sinh")]
  public  DateTime Birthday { get; set; }

  [Display(Name = "Vào CAND")]
  [ExcelColumn(Name = "Vào CAND")]
  public  DateTime DateJoin { get; set; }

  [Display(Name = "Quê quán")]
  [ExcelColumn(Name = "Quê quán")]
  public  string PlaceOfOrigin { get; set; }

  [Display(Name = "Nơi ở hiện nay")]
  [ExcelColumn(Name = "Nơi ở hiện nay")]
  public  string PlaceOfResidence { get; set; }

  [Display(Name = "Cấp bậc")]
  [ExcelColumn(Name = "Cấp bậc")]
  public  string Rank { get; set; }

  [Display(Name = "Chức vụ")]
  [ExcelColumn(Name = "Chức vụ")]
  public  string Role { get; set; }

  [Display(Name = "Đơn vị")]
  [ExcelColumn(Name = "Đơn vị")]
  public  string Department { get; set; }

  [Display(Name = "CCCD")]
  [ExcelColumn(Name = "CCCD")]
  public  string NationalId { get; set; }

  [Display(Name = "Dân tộc")]
  [ExcelColumn(Name = "Dân tộc")]
  public  string Nationality { get; set; }
  [Display(Name = "Số ngày đã nghỉ")]
  public int DaysHaveLeave { get; set; }
  [Display(Name = "Số ngày có thể nghỉ")]
  public int DaysCanLeave { get; set; }

  // 1-n
  public virtual ICollection<ChiTietNghiPhepModel> ChiTietNghiPhep { get; set; } = new List<ChiTietNghiPhepModel>();
  public virtual ICollection<ContactModel> Contact { get; set; } = new List<ContactModel>();
}
