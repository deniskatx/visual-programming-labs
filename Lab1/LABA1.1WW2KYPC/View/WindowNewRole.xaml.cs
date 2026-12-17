using System.Windows;

namespace LABA1._1WW2KYPC.View
{
    /// <summary>
    /// Логика взаимодействия для WindowNewRole.xaml
    /// </summary>
    public partial class WindowNewRole : Window
    {
        public WindowNewRole()
        {
            InitializeComponent();
            Loaded += (s, e) => TbNameRole.Focus();
        }

        private void BtSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TbNameRole.Text))
            {
                MessageBox.Show("Введите наименование должности", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            DialogResult = true;
        }
    }
}
