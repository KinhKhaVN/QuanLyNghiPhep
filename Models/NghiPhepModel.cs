namespace app.Models;

public class NghiPhepModel
{
  [Key]
  public int Id { get; set; }

  [Display(Name = "Tên Dự thảo")]
  public string Name { get; set; }
  [Display(Name = "Ngày tạo")]
  public DateTime DateCreated { get; set; }
  [Display(Name = "Số lượng CBCS tham gia")]
  public int UsersJoin { get; set; }
  [Display(Name = "Trạng thái")]
  public int State { get; set; }

  public virtual ICollection<ChiTietNghiPhepModel> ChiTietNghiPhep { get; set; } = new List<ChiTietNghiPhepModel>();
}
