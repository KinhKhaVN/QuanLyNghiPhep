namespace app.Models;

public class ChiTietNghiPhepModel
{
  [Display(Name = "Số hiệu CAND")]
  [XLColumn(Ignore = true)]
  public string UserId { get; set; }

  [XLColumn(Ignore = true)]
  public virtual UserModel User { get; set; }

  [Display(Name = "Mã nghỉ phép")]
  [XLColumn(Ignore = true)]
  public int NghiPhepID { get; set; }

  [XLColumn(Ignore = true)]
  public virtual NghiPhepModel NghiPhep { get; set; }

  [Display(Name = "Họ và tên")]
  [XLColumn(Header = "Họ và tên")]
  public string UserName { get; set; }

  [Display(Name = "Quê quán")]
  [XLColumn(Header = "Quê quán")]
  public string PlaceOfOrigin { get; set; }

  [Display(Name = "Cấp bậc")]
  [XLColumn(Header = "Cấp bậc")]
  public string Rank { get; set; }

  [Display(Name = "Chức vụ")]
  [XLColumn(Header = "Chức vụ")]
  public string Role { get; set; }

  [Display(Name = "Đơn vị")]
  [XLColumn(Header = "Đơn vị")]
  public string Department { get; set; }

  [Display(Name = "Nơi nghỉ")]
  [XLColumn(Header = "Nơi nghỉ")]
  public  string PlaceToLeave { get; set; }

  [Display(Name = "Lý do")]
  [XLColumn(Header = "Lý do")]
  public string? Reason { get; set; }

  [Display(Name = "Ngày bắt đầu nghỉ")]
  [XLColumn(Ignore = true)]
  public DateTime? DateStartLeaving { get; set; }

  [Display(Name = "Số ngày nghỉ")]
  [XLColumn(Header = "Số ngày nghỉ")]
  public int? NumberOfDaysLeave { get; set; }

  [NotMapped]
  [XLColumn(Header = "Thời gian nghỉ")]
  public string ThoiGianNghi => (DateStartLeaving.HasValue && 
                                 NumberOfDaysLeave.HasValue) 
    ? $"Từ ngày {DateStartLeaving.Value:dd/MM/yyyy} đến ngày {DateStartLeaving.Value.AddDays(NumberOfDaysLeave.Value):dd/MM/yyyy}"
    : "";

  [Display(Name = "Số ngày còn lại")]
  [XLColumn(Header = "Số ngày còn lại")]
  public int DaysRemain { get; set; }

  [Display(Name = "Tính vào phép năm")]
  [XLColumn(Ignore = true)]
  public bool? IsApplyToYearLeave { get; set; }

  [Display(Name = "Trạng thái")]
  [XLColumn(Ignore = true)]
  public string State { get; set; }
}
