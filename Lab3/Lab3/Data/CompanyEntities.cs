using System.Data.Entity;
using System.Data.Entity.SqlServer;
using WpfApp.Model;

namespace WpfApp.Data;

public class CompanyConfiguration : DbConfiguration
{
    public CompanyConfiguration() => SetProviderServices("System.Data.SqlClient", SqlProviderServices.Instance);
}

[DbConfigurationType(typeof(CompanyConfiguration))]
public class CompanyEntities : DbContext
{
    static CompanyEntities() => Database.SetInitializer(new CompanyInitializer());
    public CompanyEntities() : base("name=CompanyEntities") { }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Person> Persons { get; set; }

    protected override void OnModelCreating(DbModelBuilder builder)
    {
        builder.Entity<Person>().HasRequired(p => p.Role).WithMany(r => r.Persons)
            .HasForeignKey(p => p.RoleId).WillCascadeOnDelete(false);
    }
}

internal class CompanyInitializer : CreateDatabaseIfNotExists<CompanyEntities>
{
    protected override void Seed(CompanyEntities db)
    {
        var director = db.Roles.Add(new Role { NameRole = "Директор" });
        var accountant = db.Roles.Add(new Role { NameRole = "Бухгалтер" });
        var manager = db.Roles.Add(new Role { NameRole = "Менеджер" });
        db.Persons.Add(new Person { FirstName = "Иван", LastName = "Иванов", Birthday = new DateTime(1980, 2, 28), Role = director });
        db.Persons.Add(new Person { FirstName = "Петр", LastName = "Петров", Birthday = new DateTime(1981, 3, 20), Role = accountant });
        db.Persons.Add(new Person { FirstName = "Виктор", LastName = "Викторов", Birthday = new DateTime(1982, 4, 15), Role = manager });
    }
}
