using System.Collections.ObjectModel;
using System.Data.Entity;
using WpfApp.Data;
using WpfApp.Helper;
using WpfApp.Model;

namespace WpfApp.ViewModel;

public class PersonViewModel : DatabaseViewModel
{
    public ObservableCollection<Person> ListPerson { get; private set; }
    public Person SelectedPerson { get; set; }
    public RelayCommand AddPerson { get; }
    public RelayCommand EditPerson { get; }
    public RelayCommand DeletePerson { get; }

    public PersonViewModel(ICompanyDialogs dialogs) : base(dialogs)
    {
        AddPerson = new RelayCommand(_ => Run(db => Edit(db, null)));
        EditPerson = new RelayCommand(_ => Run(db => Edit(db, SelectedPerson)), _ => SelectedPerson != null);
        DeletePerson = new RelayCommand(_ => Run(Delete), _ => SelectedPerson != null);
        Run(Load);
    }

    private void Load(CompanyEntities db)
    {
        var people = db.Persons.AsNoTracking().Include(p => p.Role)
            .OrderBy(p => p.LastName).ThenBy(p => p.FirstName).ToList();
        ListPerson = new ObservableCollection<Person>(people);
        SelectedPerson = null;
        Changed(nameof(ListPerson));
    }

    private void Edit(CompanyEntities db, Person selected)
    {
        Person person = selected == null ? new Person { Birthday = DateTime.Today } : db.Persons.Find(selected.Id);
        var roles = db.Roles.AsNoTracking().OrderBy(r => r.NameRole).ToList();
        if (person != null && Dialogs.EditEmployee(person, roles,
            selected == null ? "Новый сотрудник" : "Редактирование сотрудника"))
        {
            if (selected == null) db.Persons.Add(person);
            db.SaveChanges();
        }
        Load(db);
    }

    private void Delete(CompanyEntities db)
    {
        Person person = db.Persons.Find(SelectedPerson.Id);
        if (person != null && Dialogs.ConfirmDeletion($"Удалить сотрудника {person.LastName} {person.FirstName}?"))
        {
            db.Persons.Remove(person);
            db.SaveChanges();
        }
        Load(db);
    }
}
