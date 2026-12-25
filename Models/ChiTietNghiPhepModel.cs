namespace app.Models;

public class ChiTietNghiPhepModel
{
  [Display(Name = "Số hiệu CAND")]
  public string UserId { get; set; }
  public virtual UserModel User { get; set; }

  [Display(Name = "Mã nghỉ phép")]
  public int NghiPhepID { get; set; }
  public virtual NghiPhepModel NghiPhep { get; set; }

  [Display(Name = "Họ và tên")]
  public string UserName { get; set; }

  [Display(Name = "Quê quán")]
  public string PlaceOfOrigin { get; set; }

  [Display(Name = "Cấp bậc")]
  public string Rank { get; set; }

  [Display(Name = "Chức vụ")]
  public string Role { get; set; }

  [Display(Name = "Đơn vị")]
  public string Department { get; set; }

  [Display(Name = "Nơi nghỉ")]
  public  string PlaceToLeave { get; set; }

  [Display(Name = "Lý do")]
  public string? Reason { get; set; }

  [Display(Name = "Ngày bắt đầu nghỉ")]
  public DateTime? DateStartLeaving { get; set; }

  [Display(Name = "Số ngày nghỉ")]
  public int? NumberOfDaysLeave { get; set; }

  [Display(Name = "Số ngày còn lại")]
  public int DaysRemain { get; set; }

  [Display(Name = "Tính vào phép năm")]
  public bool? IsApplyToYearLeave { get; set; }

  [Display(Name = "Trạng thái")]
  public string State { get; set; }
}
