using System.Windows;
using WpfApp.View;
using WpfApp.ViewModel;

namespace WpfApp;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        var dialogs = new CompanyDialogs(this);
        MainWindow = new MainWindow { DataContext = new MainWindowViewModel(dialogs) };
        MainWindow.Show();
    }
}
