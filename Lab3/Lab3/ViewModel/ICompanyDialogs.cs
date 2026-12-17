using WpfApp.Model;

namespace WpfApp.ViewModel;

public interface ICompanyDialogs
{
    void ShowEmployees();
    void ShowRoles();
    void Exit();
    bool EditEmployee(Person employee, IReadOnlyList<Role> roles, string title);
    bool EditRole(Role role, string title);
    bool ConfirmDeletion(string message);
    void ShowError(string message);
}
