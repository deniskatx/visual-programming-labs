namespace WpfApp.Model;

public class Person
{
    public const string BirthdayFormat = "dd.MM.yyyy";

    public int Id { get; set; }
    public int RoleId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Birthday { get; set; }
}
