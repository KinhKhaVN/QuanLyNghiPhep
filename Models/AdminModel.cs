namespace app.Models;

public class AdminModel
{
  [Key]
  [Required(AllowEmptyStrings = false, ErrorMessage = "Vui lòng nhập username")]
  public string Name { get; set; }

  [Required(AllowEmptyStrings = false, ErrorMessage = "Vui lòng nhập mật khẩu")]
  public string Password { get; set; } 
}
