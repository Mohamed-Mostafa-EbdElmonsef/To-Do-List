using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.EntityFrameworkCore;
using ToDoList.Data;
using ToDoList.Models;

namespace ToDoList.Controllers
{
    public class TaskController : Controller
    {
        private readonly ApplicationDbContext dbContext = new ApplicationDbContext();
        public IActionResult Index(DateTime? deadline,int page = 1)
        {
            var tasks = dbContext.Tasks.AsQueryable();
            tasks = tasks.OrderBy(e=>e.DeadLine);
            if (deadline.HasValue)
            {
                tasks = tasks.Where(e => e.DeadLine.Date == deadline.Value.Date);
            }
            
            ViewBag.TotalPages = (int)Math.Ceiling((double)tasks.Count() / 3);
            ViewBag.CurrentPage = page;
            tasks = tasks.Skip((page-1)*5).Take(5);

            return View(tasks.AsEnumerable());
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(ToDoTask task,IFormFile File)
        {
            if (File != null)
            {
                var filename = Guid.NewGuid().ToString() + File.FileName;
                var filepath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\files", filename);
                using (var stream = System.IO.File.Create(filepath))
                {
                    File.CopyTo(stream);
                }
                task.File = filename;
            }
            dbContext.Tasks.Add(task);
            dbContext.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Update(int id)
        {
            var task = dbContext.Tasks.Find(id);
            if (task == null)
            {
                return NotFound();
            }
            return View(task);

        }

        [HttpPost]
        public IActionResult Update(ToDoTask task,IFormFile File)
        {
            var FileInDb = dbContext.Tasks.AsNoTracking().FirstOrDefault(t => t.Id == task.Id);
            if (File != null)
            {
                var filename = Guid.NewGuid().ToString() + File.FileName;
                var filepath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\files", filename);
                using (var stream = System.IO.File.Create(filepath))
                {
                    File.CopyTo(stream);
                }
                task.File = filename;
                var OldFile = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\files", FileInDb.File);
                if (System.IO.File.Exists(OldFile))
                {
                    System.IO.File.Delete(OldFile);
                }
            }
            else
            {
                task.File = FileInDb.File;
            }
            dbContext.Tasks.Update(task);
            dbContext.SaveChanges();
            return View();
        }


        public IActionResult Delete(int id)
        {
            var task = dbContext.Tasks.Find(id);
            if (task == null)
            {
                return NotFound();
            }
            var OldFile = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\files", task.File);

            if (System.IO.File.Exists(OldFile))
            {
                System.IO.File.Delete(OldFile);
            }
            dbContext.Tasks.Remove(task);
            dbContext.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
