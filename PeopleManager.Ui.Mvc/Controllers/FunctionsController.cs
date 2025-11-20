using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PeopleManager.Ui.Mvc.Models;
using PeopleManager.Ui.Mvc.Repository;

namespace PeopleManager.Ui.Mvc.Controllers
{
    public class FunctionsController(PeopleManagerDbContext dbContext) : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var people = dbContext.Functions
                .Include(f => f.People)
                .ToList();
            return View(people);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create([FromForm]Function function)
        {
            dbContext.Functions.Add(function);
            dbContext.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit([FromRoute]int id)
        {
            var function = dbContext.Functions.FirstOrDefault(f => f.Id == id);
            return View(function);
        }

        [HttpPost]
        public IActionResult Edit([FromRoute] int id, [FromForm]Function function)
        {
            var dbFunction = dbContext.Functions.FirstOrDefault(f => f.Id == id);

            if (dbFunction is null)
            {
                return RedirectToAction("Index");
            }

            dbFunction.Name = function.Name;
           
            dbContext.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete([FromRoute] int id)
        {
            var function = dbContext.Functions.FirstOrDefault(f => f.Id == id);
            return View(function);
        }

        [HttpPost("[controller]/Delete/{id:int?}")]
        public IActionResult DeleteConfirmed(int id)
        {
            var dbFunction = dbContext.Functions.FirstOrDefault(f => f.Id == id);

            if (dbFunction is null)
            {
                return RedirectToAction("Index");
            }

            dbContext.Functions.Remove(dbFunction);

            dbContext.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
