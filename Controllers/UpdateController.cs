using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using To_Do_List_App.Data;

namespace To_Do_List_App.Controllers
{
    public class UpdateController : Controller
    {
        ApplicationDbContext _db;
        public UpdateController (ApplicationDbContext db)
        {
            _db = db;

        }

        public IActionResult Index()
        {
            return View();
        }


        public IActionResult GetAll(string status, string search)
        {
            var tasks = _db.toDoModels.AsQueryable();

            // Filter
            if (!string.IsNullOrEmpty(status))
            {
                if (status == "completed")
                    tasks = tasks.Where(t => t.IsComplete);
                else if (status == "pending")
                    tasks = tasks.Where(t => !t.IsComplete);
            }

            // Search
            if (!string.IsNullOrEmpty(search))
            {
                tasks = tasks.Where(t => t.Title.Contains(search));
            }

            return PartialView("partial", tasks.ToList());
        }

    }
}
