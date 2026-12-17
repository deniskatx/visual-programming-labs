using System.Windows;
using WpfApp.ViewModel;

namespace LABA1._1WW2KYPC.View
{
    /// <summary>
    /// Логика взаимодействия для WindowNewEmployee.xaml
    /// </summary>
    public partial class WindowNewEmployee : Window
    {
        public WindowNewEmployee()
        {
            InitializeComponent();
            // список должностей для выбора в ComboBox
            RoleViewModel vmRole = new RoleViewModel();
            CbRole.ItemsSource = vmRole.ListRole;
        }

        private void BtSave_Click(object sender, RoutedEventArgs e)
        {
            if (CbRole.SelectedItem == null
                || string.IsNullOrWhiteSpace(TbLastName.Text)
                || string.IsNullOrWhiteSpace(TbFirstName.Text))
            {
                MessageBox.Show("Заполните должность, фамилию и имя", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            DialogResult = true;
        }
    }
}
