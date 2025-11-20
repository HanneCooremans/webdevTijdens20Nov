using Microsoft.EntityFrameworkCore;
using PeopleManager.Ui.Mvc.Models;

namespace PeopleManager.Ui.Mvc.Repository
{
    public class PeopleManagerDbContext(DbContextOptions<PeopleManagerDbContext> options): DbContext(options)
    {
        public DbSet<Function> Functions => Set<Function>();
        public DbSet<Person> People => Set<Person>();

        public void Seed()
        {
            LoadFunctions();
            LoadPeople();

            SaveChanges();
        }

        private void LoadFunctions()
        {
            Functions.AddRange(
                new Function{Name = "Developer"},
                new Function { Name = "Team Lead" },
                new Function { Name = "Manager" });
        }

        private void LoadPeople()
        {
            var people = new List<Person>
            {
                new Person { FirstName = "Alice", LastName = "Johnson", Email = "alice.johnson@example.com" },
                new Person { FirstName = "Bob", LastName = "Smith", Email = null },
                new Person { FirstName = "Charlie", LastName = "Brown", Email = "charlie.brown@example.com" },
                new Person { FirstName = "Diana", LastName = "Miller" }, // no email, allowed
                new Person { FirstName = "Ethan", LastName = "Clark", Email = "ethan.clark@example.com" },
                new Person { FirstName = "Fiona", LastName = "Davis", Email = null },
                new Person { FirstName = "George", LastName = "Wilson", Email = "george.wilson@example.com" },
                new Person { FirstName = "Hannah", LastName = "Lopez" }, // left out
                new Person { FirstName = "Ian", LastName = "Martinez", Email = "ian.martinez@example.com" },
                new Person { FirstName = "Julia", LastName = "Taylor", Email = null }
            };

            People.AddRange(people);

        }
    }
}
