namespace app.Models;

public class ContactModel
{
  [Key]
  public int Id { get; set; }

  [StringLength(11)]
  public string PhoneNumber { get; set; }

  // link to User
  public string UserId { get; set; }
  public virtual UserModel User { get; set; } = null;
}
