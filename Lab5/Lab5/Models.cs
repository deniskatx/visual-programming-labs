using System.ComponentModel.DataAnnotations;
using System.Reflection;
namespace Lab5;

public abstract class Entry
{
    public int Id { get; set; }
    public Entry Copy() => (Entry)MemberwiseClone();
    public IEnumerable<PropertyInfo> Fields => GetType().GetProperties()
        .Where(p => p.IsDefined(typeof(DisplayAttribute)));
    public static string Label(PropertyInfo p) => p.GetCustomAttribute<DisplayAttribute>()!.Name!;
    public string Format(PropertyInfo p) => p.GetValue(this) switch
    {
        DateTime date => date.ToString("dd.MM.yyyy"),
        bool done => done ? "Выполнена" : "В работе",
        decimal value => value.ToString("0.00"),
        var value => value?.ToString() ?? ""
    };
}
public class Todo : Entry
{
    [Display(Name="Название"), Required(ErrorMessage="Введите название")]
    public string Title { get; set; } = "";
    [Display(Name="Описание"), Required(ErrorMessage="Введите описание")]
    public string Description { get; set; } = "";
    [Display(Name="Срок выполнения")]
    public DateTime Due { get; set; } = DateTime.Today;
    [Display(Name="Выполнена")]
    public bool Done { get; set; }
}
public class Film : Entry
{
    [Display(Name="Название"), Required(ErrorMessage="Введите название")]
    public string Title { get; set; } = "";
    [Display(Name="Режиссёр"), Required(ErrorMessage="Введите режиссёра")]
    public string Director { get; set; } = "";
    [Display(Name="Год выхода"), Range(1888,2100,ErrorMessage="Укажите год от 1888 до 2100")]
    public int Year { get; set; } = DateTime.Today.Year;
    [Display(Name="Рейтинг"), Range(1,10,ErrorMessage="Укажите рейтинг от 1 до 10")]
    public int Rating { get; set; } = 8;
}
public class Product : Entry
{
    [Display(Name="Наименование"), Required(ErrorMessage="Введите наименование")]
    public string Name { get; set; } = "";
    [Display(Name="Категория"), Required(ErrorMessage="Введите категорию")]
    public string Category { get; set; } = "";
    [Display(Name="Цена, ₽"), Range(0,1000000000,ErrorMessage="Проверьте цену")]
    public decimal Price { get; set; }
    [Display(Name="Количество"), Range(0,int.MaxValue,ErrorMessage="Количество не может быть отрицательным")]
    public int Quantity { get; set; }
}
public class Contact : Entry
{
    [Display(Name="ФИО"), Required(ErrorMessage="Укажите ФИО")]
    public string Name { get; set; } = "";
    [Display(Name="Телефон"), Required(ErrorMessage="Укажите телефон"), Phone(ErrorMessage="Проверьте телефон")]
    public string PhoneNumber { get; set; } = "";
    [Display(Name="Email"), Required(ErrorMessage="Укажите почту"), EmailAddress(ErrorMessage="Проверьте почту")]
    public string Email { get; set; } = "";
    [Display(Name="Организация"), Required(ErrorMessage="Укажите организацию")]
    public string Company { get; set; } = "";
}
public class Student : Entry
{
    [Display(Name="ФИО"), Required(ErrorMessage="Укажите ФИО")]
    public string Name { get; set; } = "";
    [Display(Name="Группа"), Required(ErrorMessage="Укажите группу")]
    public string Group { get; set; } = "";
    [Display(Name="Курс"), Range(1,6,ErrorMessage="Укажите курс от 1 до 6")]
    public int Course { get; set; } = 1;
    [Display(Name="Средний балл"), Range(0,5,ErrorMessage="Укажите балл от 0 до 5")]
    public decimal Grade { get; set; }
}
