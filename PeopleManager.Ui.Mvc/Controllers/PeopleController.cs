using Microsoft.AspNetCore.Mvc;
using PeopleManager.Ui.Mvc.Models;

namespace PeopleManager.Ui.Mvc.Controllers
{
    public class PeopleController : Controller
    {
        public IActionResult Index()
        {
            var people = GetPeople();
            return View(people);
        }

        private IList<Person> GetPeople()
        {
            return new List<Person>
            {
                new (){ FirstName = "Bavo", LastName = "Ketels", Email = "bavo.ketels@example.com" },
                new (){ FirstName = "Emma", LastName = "Johnson", Email = "emma.johnson@example.com" },
                new (){ FirstName = "Liam", LastName = "Williams", Email = "liam.williams@example.com" },
                new (){ FirstName = "Olivia", LastName = "Brown", Email = "olivia.brown@example.com" },
                new (){ FirstName = "Noah", LastName = "Davis" },
                new (){ FirstName = "Ava", LastName = "Miller", Email = "ava.miller@example.com" },
                new (){ FirstName = "Lucas", LastName = "Garcia", Email = "lucas.garcia@example.com" },
                new (){ FirstName = "Sophia", LastName = "Martinez" },
                new (){ FirstName = "Ethan", LastName = "Rodriguez", Email = "ethan.rodriguez@example.com" },
                new (){ FirstName = "Isabella", LastName = "Wilson", Email = "isabella.wilson@example.com" }
            };
        }
    }
}
