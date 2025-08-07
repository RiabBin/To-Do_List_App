using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using To_Do_List_App.Data;
using To_Do_List_App.Models;

namespace To_Do_List_App.Controllers
{
    public class TODoIndexController : Controller
    {
        ApplicationDbContext _db;
        public TODoIndexController(ApplicationDbContext db)
        {
            _db = db;

        }
        public IActionResult Index()
        {
            var TotalTodo = _db.toDoModels.OrderByDescending(t => t.createArt).ToList();
            return View(TotalTodo);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(ToDoModel toDoModel)
        {
            if (ModelState.IsValid)
            {
                _db.Add(toDoModel);
                await _db.SaveChangesAsync();
                return RedirectToAction("Index");

            }

            return View(toDoModel);
        }


        public IActionResult Edit(int id)
        {
            var item = _db.toDoModels.Find(id);
            if (item == null)
            {
                return NotFound();
            }
            return View(item);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ToDoModel toDoModel)
        {
            if (ModelState.IsValid)
            {
                _db.Update(toDoModel);
                await _db.SaveChangesAsync();
                return RedirectToAction("Index");

            }

            return View(toDoModel);
        }

        // GET: TODoIndex/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var item = _db.toDoModels.Find(id);

            if (item == null)
                return NotFound();

            return View(item); // Delete.cshtml view রিটার্ন করছে
        }

        // POST: TODoIndex/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _db.toDoModels.FindAsync(id); // ✅ Async ব্যবহার করাই ভালো

            if (item != null) // ❌ item! == null => এটা null-check নয়
            {
                _db.toDoModels.Remove(item);
                await _db.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

    }
}
