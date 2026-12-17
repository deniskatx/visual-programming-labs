using System.Windows;
using WpfApp.Model;

namespace WpfApp.View;

public partial class WindowNewEmployee : Window
{
    public WindowNewEmployee(IReadOnlyList<Role> roles)
    {
        InitializeComponent();
        CbRole.ItemsSource = roles;
    }

    private void BtSave_Click(object sender, RoutedEventArgs e)
    {
        if (CbRole.SelectedItem == null || string.IsNullOrWhiteSpace(TbFirstName.Text) ||
            string.IsNullOrWhiteSpace(TbLastName.Text) || ClBirthday.SelectedDate == null)
        {
            MessageBox.Show(this, "Заполните все поля сотрудника.", "Проверка данных");
            return;
        }
        DialogResult = true;
    }
}
