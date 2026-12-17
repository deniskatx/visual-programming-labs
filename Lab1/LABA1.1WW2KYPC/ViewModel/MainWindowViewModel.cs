using System.Windows;
using LABA1._1WW2KYPC.View;
using WpfApp.Helper;

namespace WpfApp.ViewModel
{
    /// <summary>
    /// ViewModel главного окна: команды открытия окон и выхода из приложения
    /// </summary>
    public class MainWindowViewModel
    {
        /// <summary>
        /// команда открытия окна "Сотрудники"
        /// </summary>
        private RelayCommand openEmployee;
        public RelayCommand OpenEmployee
        {
            get
            {
                return openEmployee ??
                    (openEmployee = new RelayCommand(obj =>
                    {
                        WindowEmployee wnEmployee = new WindowEmployee
                        {
                            Title = "Сотрудники"
                        };
                        wnEmployee.ShowDialog();
                    }));
            }
        }

        /// <summary>
        /// команда открытия окна "Должности"
        /// </summary>
        private RelayCommand openRole;
        public RelayCommand OpenRole
        {
            get
            {
                return openRole ??
                    (openRole = new RelayCommand(obj =>
                    {
                        WindowRole wnRole = new WindowRole
                        {
                            Title = "Должности"
                        };
                        wnRole.ShowDialog();
                    }));
            }
        }

        /// <summary>
        /// команда выхода из приложения
        /// </summary>
        private RelayCommand exitApp;
        public RelayCommand ExitApp
        {
            get
            {
                return exitApp ??
                    (exitApp = new RelayCommand(obj =>
                    {
                        Application.Current.Shutdown();
                    }));
            }
        }
    }
}
