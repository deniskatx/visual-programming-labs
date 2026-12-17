using System.Collections.ObjectModel;
using System.Data.Entity;
using WpfApp.Data;
using WpfApp.Helper;
using WpfApp.Model;

namespace WpfApp.ViewModel;

public class RoleViewModel : DatabaseViewModel
{
    public ObservableCollection<Role> ListRole { get; private set; }
    public Role SelectedRole { get; set; }
    public RelayCommand AddRole { get; }
    public RelayCommand EditRole { get; }
    public RelayCommand DeleteRole { get; }

    public RoleViewModel(ICompanyDialogs dialogs) : base(dialogs)
    {
        AddRole = new RelayCommand(_ => Run(db => Edit(db, null)));
        EditRole = new RelayCommand(_ => Run(db => Edit(db, SelectedRole)), _ => SelectedRole != null);
        DeleteRole = new RelayCommand(_ => Run(Delete), _ => SelectedRole != null);
        Run(Load);
    }

    private void Load(CompanyEntities db)
    {
        ListRole = new ObservableCollection<Role>(db.Roles.AsNoTracking().OrderBy(r => r.NameRole).ToList());
        SelectedRole = null;
        Changed(nameof(ListRole));
    }

    private void Edit(CompanyEntities db, Role selected)
    {
        Role role = selected == null ? new Role() : db.Roles.Find(selected.Id);
        if (role != null && Dialogs.EditRole(role, selected == null ? "Новая должность" : "Редактирование должности"))
        {
            if (selected == null) db.Roles.Add(role);
            db.SaveChanges();
        }
        Load(db);
    }

    private void Delete(CompanyEntities db)
    {
        Role role = db.Roles.Find(SelectedRole.Id);
        if (role != null && db.Persons.Any(p => p.RoleId == role.Id))
            Dialogs.ShowError("Сначала назначьте сотрудникам другую должность.");
        else if (role != null && Dialogs.ConfirmDeletion($"Удалить должность «{role.NameRole}»?"))
        {
            db.Roles.Remove(role);
            db.SaveChanges();
        }
        Load(db);
    }
}
