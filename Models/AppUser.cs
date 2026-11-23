using System.ComponentModel.DataAnnotations;

namespace Web_API_for_Contacts_2._0.Models;

public class AppUser
{
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Email { get; set; } = null!;

    [Required]
    public string PasswordHash { get; set; } = null!;

    [Required]
    [MaxLength(50)]
    public string Role { get; set; } = "User";

    public virtual ICollection<Person> Persons { get; set; } = new List<Person>();
}
