using System.Windows;
namespace Lab4;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var model = new MainViewModel();
        DataContext = model;
        Closed += (_, _) => model.CancelCommand.Execute(null);
    }
}
