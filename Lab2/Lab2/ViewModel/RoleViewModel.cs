using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows;
using LABA1._1WW2KYPC.View;
using Newtonsoft.Json;
using WpfApp.Helper;
using WpfApp.Model;

namespace WpfApp.ViewModel;

public class RoleViewModel : INotifyPropertyChanged
{
    private static readonly string path = Path.Combine(AppContext.BaseDirectory, "DataModels", "RoleData.json");
    private Role selectedRole;

    public RoleViewModel()
    {
        ListRole = LoadRole();
        AddRole = new RelayCommand(_ => Add());
        EditRole = new RelayCommand(_ => Edit(), _ => SelectedRole != null);
        DeleteRole = new RelayCommand(_ => Delete(), _ => SelectedRole != null);
    }

    public ObservableCollection<Role> ListRole { get; }
    public RelayCommand AddRole { get; }
    public RelayCommand EditRole { get; }
    public RelayCommand DeleteRole { get; }

    public Role SelectedRole
    {
        get => selectedRole;
        set
        {
            selectedRole = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedRole)));
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public static ObservableCollection<Role> LoadRole()
    {
        string json = File.ReadAllText(path);
        return JsonConvert.DeserializeObject<ObservableCollection<Role>>(json)
            ?? throw new JsonSerializationException("В RoleData.json должен быть массив должностей.");
    }

    private bool SaveChanges(IEnumerable<Role> roles)
    {
        try
        {
            string json = JsonConvert.SerializeObject(roles, Formatting.Indented);
            File.WriteAllText(path, json);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            MessageBox.Show($"Не удалось сохранить RoleData.json.\n{ex.Message}");
            return false;
        }
    }

    private void Add()
    {
        // Удалённый код нельзя выдавать снова, пока на него ссылается сотрудник.
        int max = ListRole.Select(role => role.Id).Concat(PersonViewModel.LoadPerson().Select(person => person.RoleId))
            .DefaultIfEmpty().Max();
        var role = new Role { Id = max + 1 };
        var window = new WindowNewRole { Title = "Новая должность", DataContext = role };

        if (window.ShowDialog() == true && SaveChanges(ListRole.Append(role)))
        {
            ListRole.Add(role);
            SelectedRole = role;
        }
    }

    private void Edit()
    {
        Role original = SelectedRole;
        var edited = new Role(original.Id, original.NameRole);
        var window = new WindowNewRole { Title = "Редактирование должности", DataContext = edited };

        if (window.ShowDialog() == true && SaveChanges(ListRole.Select(role => role == original ? edited : role)))
            original.NameRole = edited.NameRole;
    }

    private void Delete()
    {
        Role role = SelectedRole;
        if (MessageBox.Show($"Удалить должность «{role.NameRole}»?", "Подтверждение",
            MessageBoxButton.OKCancel, MessageBoxImage.Warning) == MessageBoxResult.OK &&
            SaveChanges(ListRole.Where(item => item != role)))
        {
            ListRole.Remove(role);
        }
    }
}
