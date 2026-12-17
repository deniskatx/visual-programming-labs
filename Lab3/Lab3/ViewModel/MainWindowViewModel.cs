using WpfApp.Helper;

namespace WpfApp.ViewModel;

public class MainWindowViewModel
{
    public MainWindowViewModel(ICompanyDialogs dialogs)
    {
        OpenEmployee = new RelayCommand(_ => dialogs.ShowEmployees());
        OpenRole = new RelayCommand(_ => dialogs.ShowRoles());
        ExitApp = new RelayCommand(_ => dialogs.Exit());
    }

    public RelayCommand OpenEmployee { get; }
    public RelayCommand OpenRole { get; }
    public RelayCommand ExitApp { get; }
}
