using System.ComponentModel.DataAnnotations;

namespace WpfApp.Model;

public class Role
{
    public int Id { get; set; }
    [Required, MaxLength(120)]
    public string NameRole { get; set; }
    public virtual ICollection<Person> Persons { get; set; } = new List<Person>();
}
