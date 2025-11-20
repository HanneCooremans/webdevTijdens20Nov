using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PeopleManager.Ui.Mvc.Models;
using PeopleManager.Ui.Mvc.Repository;

namespace PeopleManager.Ui.Mvc.Controllers
{
    public class PeopleController(PeopleManagerDbContext dbContext) : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var people = dbContext.People
                .Include(p => p.Function)
                .ToList();
            return View(people);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var functions = dbContext.Functions.ToList();
            ViewBag.Functions = functions;
            return View();
        }

        [HttpPost]
        public IActionResult Create([FromForm]Person person)
        {
            dbContext.People.Add(person);
            dbContext.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit([FromRoute] int id)
        {
            var person = dbContext.People.FirstOrDefault(p => p.Id == id);
            var functions = dbContext.Functions.ToList();
            ViewBag.Functions = functions;
            return View(person);
        }

        [HttpPost]
        public IActionResult Edit([FromRoute]int id, [FromForm]Person person)
        {
            var dbPerson = dbContext.People.FirstOrDefault(p => p.Id == id);

            if (dbPerson is null)
            {
                return RedirectToAction("Index");
            }

            dbPerson.FirstName = person.FirstName;
            dbPerson.LastName = person.LastName;
            dbPerson.Email = person.Email;
            dbPerson.FunctionId = person.FunctionId;

            dbContext.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete([FromRoute] int id)
        {
            var person = dbContext.People.FirstOrDefault(p => p.Id == id);
            return View(person);
        }

        [HttpPost("[controller]/Delete/{id:int?}")]
        public IActionResult DeleteConfirmed(int id)
        {
            var dbPerson = dbContext.People.FirstOrDefault(p => p.Id == id);

            if (dbPerson is null)
            {
                return RedirectToAction("Index");
            }

            dbContext.People.Remove(dbPerson);


            dbContext.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
