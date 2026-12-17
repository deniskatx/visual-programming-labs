using System.ComponentModel.DataAnnotations;

namespace WpfApp.Model;

public class Person
{
    public int Id { get; set; }
    public int RoleId { get; set; }
    public virtual Role Role { get; set; }
    [Required, MaxLength(100)]
    public string FirstName { get; set; }
    [Required, MaxLength(100)]
    public string LastName { get; set; }
    public DateTime Birthday { get; set; }
}
