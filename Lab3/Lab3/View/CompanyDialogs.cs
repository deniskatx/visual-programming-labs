using System.IO;
using System.Windows;
using WpfApp.Data;
using WpfApp.Model;
using WpfApp.ViewModel;

namespace WpfApp.View;

public sealed class CompanyDialogs : ICompanyDialogs
{
    private readonly Application app;

    public CompanyDialogs(Application app)
    {
        this.app = app;
    }

    public void ShowEmployees() => ShowDataWindow(() => new WindowEmployee
    {
        DataContext = new PersonViewModel(this)
    });

    public void ShowRoles() => ShowDataWindow(() => new WindowRole
    {
        DataContext = new RoleViewModel(this)
    });

    public void Exit() => app.Shutdown();

    public bool EditEmployee(Person employee, IReadOnlyList<Role> roles, string title)
    {
        var window = new WindowNewEmployee(roles)
        {
            Owner = ActiveWindow,
            DataContext = employee,
            Title = title
        };
        return window.ShowDialog() == true;
    }

    public bool EditRole(Role role, string title)
    {
        var window = new WindowNewRole
        {
            Owner = ActiveWindow,
            DataContext = role,
            Title = title
        };
        return window.ShowDialog() == true;
    }

    public bool ConfirmDeletion(string message) =>
        MessageBox.Show(ActiveWindow, message, "Подтверждение удаления",
            MessageBoxButton.OKCancel, MessageBoxImage.Warning) == MessageBoxResult.OK;

    public void ShowError(string message) =>
        MessageBox.Show(ActiveWindow, message, "Лабораторная работа № 3",
            MessageBoxButton.OK, MessageBoxImage.Warning);

    private Window ActiveWindow => app.Windows.OfType<Window>().FirstOrDefault(window => window.IsActive) ?? app.MainWindow;

    private void ShowDataWindow(Func<Window> createWindow)
    {
        try
        {
            Window window = createWindow();
            window.Owner = app.MainWindow;
            window.ShowDialog();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ShowError($"Не удалось загрузить данные из базы данных.\n{ex.Message}");
        }
    }
}
