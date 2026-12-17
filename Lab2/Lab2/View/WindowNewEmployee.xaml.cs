using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WpfApp.Model;

namespace LABA1._1WW2KYPC.View;

public partial class WindowNewEmployee : Window
{
    public WindowNewEmployee(IReadOnlyList<Role> roles)
    {
        InitializeComponent();
        CbRole.ItemsSource = roles;
    }

    private void TbBirthday_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        var employee = (PersonDpo)DataContext;
        ClBirthday.SelectedDate = DateTime.TryParseExact(employee.Birthday, Person.BirthdayFormat,
            CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime birthday) ? birthday : null;
        TbBirthday.Visibility = Visibility.Hidden;
        ClBirthday.Visibility = Visibility.Visible;
        ClBirthday.Focus();
        ClBirthday.IsDropDownOpen = true;
    }

    private void ClBirthday_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
    {
        if (DataContext is PersonDpo employee && ClBirthday.SelectedDate is DateTime birthday)
            employee.Birthday = birthday.ToString(Person.BirthdayFormat, CultureInfo.InvariantCulture);
    }

    private void ClBirthday_CalendarClosed(object sender, RoutedEventArgs e)
    {
        ClBirthday.Visibility = Visibility.Hidden;
        TbBirthday.Visibility = Visibility.Visible;
    }

    private void BtSave_Click(object sender, RoutedEventArgs e)
    {
        if (CbRole.SelectedItem == null ||
            string.IsNullOrWhiteSpace(TbLastName.Text) ||
            string.IsNullOrWhiteSpace(TbFirstName.Text) ||
            !DateTime.TryParseExact(((PersonDpo)DataContext).Birthday, Person.BirthdayFormat,
                CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
        {
            MessageBox.Show(this, "Заполните должность, фамилию, имя и дату рождения.", "Предупреждение",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        DialogResult = true;
    }
}
