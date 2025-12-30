using System.ComponentModel.DataAnnotations;

namespace Dto
{
  public class DtoUser_Name_Gmail
  {
       
    public int UserId { get; set; }

    [Required(ErrorMessage = "Gmail is required")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public string Gmail { get; set; }

    public string UserFirstName { get; set; }

    public string UserLastname { get; set; }
        }
}
