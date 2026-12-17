using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Windows;
using LABA1._1WW2KYPC.View;
using Newtonsoft.Json;
using WpfApp.Helper;
using WpfApp.Model;

namespace WpfApp.ViewModel;

public class PersonViewModel : INotifyPropertyChanged
{
    private static readonly string path = Path.Combine(AppContext.BaseDirectory, "DataModels", "PersonData.json");
    private readonly ObservableCollection<Role> roles;
    private PersonDpo selectedPersonDpo;

    public PersonViewModel()
    {
        roles = RoleViewModel.LoadRole();
        ListPerson = LoadPerson();
        ListPersonDpo = new ObservableCollection<PersonDpo>(ListPerson.Select(person => ToDisplayPerson(person)));
        AddPerson = new RelayCommand(_ => EditEmployee(null));
        EditPerson = new RelayCommand(_ => EditEmployee(SelectedPersonDpo), _ => SelectedPersonDpo != null);
        DeletePerson = new RelayCommand(_ => Delete(), _ => SelectedPersonDpo != null);
    }

    public ObservableCollection<Person> ListPerson { get; }
    public ObservableCollection<PersonDpo> ListPersonDpo { get; }
    public RelayCommand AddPerson { get; }
    public RelayCommand EditPerson { get; }
    public RelayCommand DeletePerson { get; }

    public PersonDpo SelectedPersonDpo
    {
        get => selectedPersonDpo;
        set
        {
            selectedPersonDpo = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedPersonDpo)));
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public static ObservableCollection<Person> LoadPerson()
    {
        string json = File.ReadAllText(path);
        return JsonConvert.DeserializeObject<ObservableCollection<Person>>(json)
            ?? throw new JsonSerializationException("В PersonData.json должен быть массив сотрудников.");
    }

    private bool SaveChanges(IEnumerable<Person> persons)
    {
        try
        {
            string json = JsonConvert.SerializeObject(persons, Formatting.Indented);
            File.WriteAllText(path, json);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            MessageBox.Show($"Не удалось сохранить PersonData.json.\n{ex.Message}");
            return false;
        }
    }

    private PersonDpo ToDisplayPerson(Person person)
    {
        Role role = roles.FirstOrDefault(new FindRole(person.RoleId).RolePredicate);
        return new PersonDpo
        {
            Id = person.Id, RoleId = person.RoleId, RoleName = role?.NameRole ?? "Не задано",
            FirstName = person.FirstName, LastName = person.LastName, Birthday = person.Birthday
        };
    }

    private void EditEmployee(PersonDpo original)
    {
        var edited = original?.ShallowCopy() ?? new PersonDpo
        {
            Id = ListPerson.Select(person => person.Id).DefaultIfEmpty().Max() + 1,
            Birthday = DateTime.Today.ToString(Person.BirthdayFormat, CultureInfo.InvariantCulture)
        };
        var window = new WindowNewEmployee(roles)
        {
            Title = original == null ? "Новый сотрудник" : "Редактирование сотрудника",
            DataContext = edited
        };

        if (window.ShowDialog() != true)
            return;

        var person = new Person
        {
            Id = edited.Id, RoleId = edited.RoleId.Value, Birthday = edited.Birthday,
            FirstName = edited.FirstName.Trim(), LastName = edited.LastName.Trim()
        };
        var row = ToDisplayPerson(person);

        if (original == null)
        {
            if (!SaveChanges(ListPerson.Append(person)))
                return;
            ListPerson.Add(person);
            ListPersonDpo.Add(row);
        }
        else
        {
            var finder = new FindPerson(person.Id);
            Person previous = ListPerson.First(finder.PersonPredicate);
            if (!SaveChanges(ListPerson.Select(item => item == previous ? person : item)))
                return;
            ListPerson[ListPerson.IndexOf(previous)] = person;
            ListPersonDpo[ListPersonDpo.IndexOf(original)] = row;
        }

        SelectedPersonDpo = row;
    }

    private void Delete()
    {
        PersonDpo row = SelectedPersonDpo;
        if (MessageBox.Show($"Удалить сотрудника {row.LastName} {row.FirstName}?", "Подтверждение",
            MessageBoxButton.OKCancel, MessageBoxImage.Warning) != MessageBoxResult.OK)
            return;

        Person person = ListPerson.First(new FindPerson(row.Id).PersonPredicate);
        if (!SaveChanges(ListPerson.Where(item => item != person)))
            return;

        ListPerson.Remove(person);
        ListPersonDpo.Remove(row);
    }
}
