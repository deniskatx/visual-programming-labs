using System.ComponentModel;
using System.Data.Common;
using System.Data.Entity.Core;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using WpfApp.Data;

namespace WpfApp.ViewModel;

public abstract class DatabaseViewModel : INotifyPropertyChanged
{
    protected readonly ICompanyDialogs Dialogs;
    protected DatabaseViewModel(ICompanyDialogs dialogs) => Dialogs = dialogs;
    public event PropertyChangedEventHandler PropertyChanged;
    protected void Changed(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    protected void Run(Action<CompanyEntities> action)
    {
        try
        {
            using var db = new CompanyEntities();
            action(db);
        }
        catch (Exception ex) when (ex is DbException or EntityException or DbUpdateException
            or DbEntityValidationException or InvalidOperationException)
        {
            Dialogs.ShowError("Ошибка работы с базой данных.\n" + ex.GetBaseException().Message);
        }
    }
}
