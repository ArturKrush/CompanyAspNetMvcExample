using CompanyAspNetMvcExample.Data;
using CompanyAspNetMvcExample.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CompanyAspNetMvcExample.Controllers
{
    public class NoteController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NoteController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(int employeeId)
        {
            /* У цьому запиті вибирається співробітник Employee по вказаному Id,
             нотатки Notes цього Employee, а також теги Tags з цих нотаток */

            /* Спочатку робиться JOIN таблиці Employees з таблицею Notes по полю з такою ж назвою,
            далі Notes JOIN'иться із зв'язуючою таблицею NotesTags, а NotesTags JOIN'иться з 
            Tags по полю Tag для отримання імені тегу*/
            var employee = _context.Employees.
                Include(e => e.Notes).
                ThenInclude(n => n.NoteTags).
                ThenInclude(nt => nt.Tag).
                FirstOrDefault(e => e.Id == employeeId);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        public IActionResult Edit(int? id)
        {
            var note = _context.Notes.Find(id);

            if (note == null)
            {
                return NotFound();
            }

            return View(note);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.Employees.Update(employee);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(employee);
        }
    }
}
