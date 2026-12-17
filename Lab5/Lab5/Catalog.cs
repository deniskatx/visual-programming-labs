using System.Collections.ObjectModel;
namespace Lab5;

public class Catalog
{
    public static readonly string[] Names = ["","Трекер задач","Каталог фильмов","Склад","Телефонный справочник","Учёт студентов"];
    public static Entry New(int type) => type switch
    {
        1 => new Todo(), 2 => new Film(), 3 => new Product(),
        4 => new Contact(), 5 => new Student(), _ => throw new ArgumentOutOfRangeException()
    };
    private readonly ObservableCollection<Entry> items = [];
    private readonly object gate = new();
    private int next;
    public event Action? Changed;

    public Catalog()
    {
        items.CollectionChanged += (_,_) => Changed?.Invoke();
        Add(new Todo { Title="Подготовить отчёт", Description="Добавить снимки экрана", Due=DateTime.Today.AddDays(2) });
        Add(new Todo { Title="Проверить проект", Description="Запустить два окна", Done=true });
        Add(new Todo { Title="Подготовить доклад", Description="Составить план защиты", Due=DateTime.Today.AddDays(4) });
        Add(new Film { Title="Солярис", Director="Андрей Тарковский", Year=1972, Rating=9 });
        Add(new Film { Title="Курьер", Director="Карен Шахназаров", Year=1986, Rating=8 });
        Add(new Product { Name="Маркер", Category="Канцтовары", Price=85, Quantity=32 });
        Add(new Product { Name="Блокнот", Category="Бумага", Price=149, Quantity=15 });
        Add(new Contact { Name="Анна Мирова", PhoneNumber="+1 202 555 0113", Email="anna@example.org", Company="Спектр" });
        Add(new Contact { Name="Олег Орлов", PhoneNumber="+1 202 555 0114", Email="oleg@example.org", Company="Вектор" });
        Add(new Student { Name="Ирина Ильина", Group="БАИ-24-01", Course=3, Grade=4.8m });
        Add(new Student { Name="Павел Котов", Group="БАИ-25-02", Course=2, Grade=4.3m });
    }

    public Entry[] List(int type)
    {
        var model = New(type).GetType();
        lock(gate) return items.Where(x=>x.GetType()==model).Select(x=>x.Copy()).ToArray();
    }
    public void Add(Entry entry)
    {
        lock(gate)
        {
            var copy = entry.Copy();
            copy.Id = ++next;
            items.Add(copy);
        }
    }
    public bool Update(Entry entry)
    {
        lock(gate)
        {
            int index = items.IndexOf(items.FirstOrDefault(x=>x.Id==entry.Id && x.GetType()==entry.GetType())!);
            if(index < 0) return false;
            items[index] = entry.Copy();
            return true;
        }
    }
    public void Delete(int id)
    {
        lock(gate)
        {
            var item = items.FirstOrDefault(x=>x.Id==id);
            if(item != null) items.Remove(item);
        }
    }
}
