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

        public IActionResult Index(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            /* У цьому запиті вибирається співробітник Employee по вказаному Id,
             нотатки Notes цього Employee, а також теги Tags з цих нотаток */

            /* Спочатку робиться JOIN таблиці Employees з таблицею Notes по полю з такою ж назвою,
            далі Notes JOIN'иться із зв'язуючою таблицею NotesTags, а NotesTags JOIN'иться з 
            Tags по полю Tag для отримання імені тегу*/
            var employee = _context.Employees.
                Include(e => e.Notes).
                ThenInclude(n => n.NoteTags).
                ThenInclude(nt => nt.Tag).
                FirstOrDefault(e => e.Id == id);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            // 1. Завантажуємо Note разом з тегами (Include)
            var note = await _context.Notes
                .Include(n => n.NoteTags)
                .ThenInclude(nt => nt.Tag)
                .FirstOrDefaultAsync(n => n.Id == id);

            if (note == null)
            {
                return NotFound();
            }

            // 2. Формуємо рядок тегів через пробіл для відображення у полі
            // Select бере імена, Join склеює їх
            string tagsString = string.Join(" ", note.NoteTags.Select(nt => nt.Tag.Name));

            // 3. Кладемо в ViewBag, щоб View могло це прочитати
            ViewBag.TagsLine = tagsString;

            return View(note);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Note note, string? tagsLine)
        {
            if (id != note.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // 1. Дістаємо ОРИГІНАЛ з бази з усіма зв'язками
                    // Нам потрібно Tracking (відстеження), щоб EF зрозумів зміни
                    var noteToUpdate = await _context.Notes
                        .Include(n => n.NoteTags)
                        .ThenInclude(nt => nt.Tag)
                        .FirstOrDefaultAsync(n => n.Id == id);

                    if (noteToUpdate == null) return NotFound();

                    // 2. Оновлюємо прості поля
                    noteToUpdate.Title = note.Title;
                    noteToUpdate.Text = note.Text;

                    // 3. ЛОГІКА ТЕГІВ
                    // Розбиваємо рядок на масив, видаляємо зайві пробіли і дублікати
                    var inputTags = (tagsLine ?? "")
                        .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                        .Distinct()
                        .ToList();

                    // Очищаємо поточні зв'язки (EF видалить записи з таблиці NoteTags)
                    // Самі теги з таблиці Tags не видаляються, видаляються тільки зв'язки!
                    noteToUpdate.NoteTags.Clear();

                    // Проходимо по кожному тегу, який ввів користувач
                    foreach (var tagName in inputTags)
                    {
                        // Шукаємо, чи є такий тег в базі
                        var existingTag = await _context.Tags
                            .FirstOrDefaultAsync(t => t.Name == tagName);

                        if (existingTag != null)
                        {
                            // Тег є - просто створюємо зв'язок
                            noteToUpdate.NoteTags.Add(new NoteTags { Tag = existingTag });
                        }
                        else
                        {
                            // Тегу немає - створюємо новий Тег і зв'язок
                            var newTag = new Tag { Name = tagName };
                            noteToUpdate.NoteTags.Add(new NoteTags { Tag = newTag });
                        }
                    }

                    // 4. Зберігаємо всі зміни (EF сам розбереться з INSERT/UPDATE/DELETE)
                    _context.Update(noteToUpdate);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Notes.Any(e => e.Id == note.Id)) return NotFound();
                    else throw;
                }

                // Важливо: перенаправляти потрібно з правильним параметром, якщо ваш Index його чекає
                // Але оскільки ви редагуєте Note, у нього є AuthorId. 
                // Якщо Note/Index показує нотатки конкретного юзера, треба передати AuthorId.
                // Якщо Note/Index показує просто всі нотатки - то просто Index.
                return RedirectToAction(nameof(Index), new { id = note.AuthorId });
            }

            // Якщо помилка валідації - повертаємо рядок назад у форму
            ViewBag.TagsLine = tagsLine;
            return View(note);
        }

        public IActionResult Create(int employeeId)
        {
            var note = new Note { AuthorId = employeeId };
            return View(note);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Note note, string? tagsRow)
        {
            // Якщо AuthorId прийшов 0 (наприклад, забули hidden input), це проблема
            if (note.AuthorId == 0)
            {
                ModelState.AddModelError("", "Author not found");
            }

            if (ModelState.IsValid)
            {
                var inputTags = (tagsRow ?? "")
                        .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                        .Distinct()
                        .ToList();

                note.NoteTags = new List<NoteTags>();

                // Проходимо по кожному тегу, який ввів користувач
                foreach (var tagName in inputTags)
                {
                    // Шукаємо, чи є такий тег в базі
                    var existingTag = await _context.Tags
                        .FirstOrDefaultAsync(t => t.Name == tagName);

                    if (existingTag != null)
                    {
                        note.NoteTags.Add(new NoteTags { Tag = existingTag });
                    }
                    else
                    {
                        var newTag = new Tag { Name = tagName };
                        note.NoteTags.Add(new NoteTags { Tag = newTag });
                    }
                }
                _context.Notes.Add(note);
                _context.SaveChanges();
                return RedirectToAction("Index", new {id = note.AuthorId});
            }
            // Якщо помилка валідації - повертаємо введені теги назад у форму
            // Можна через ViewBag, щоб користувач не вводив їх заново
            ViewBag.TagsRow = tagsRow;

            return View(note);
        }

        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var note = _context.Notes.Find(id);

            if (note == null)
            {
                return NotFound();
            }

            return View(note);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteNote(int? id)
        {
            var note = _context.Notes.Find(id);
            if (note == null)
            {
                return NotFound();
            }
            _context.Notes.Remove(note);
            _context.SaveChanges();

            return RedirectToAction("Index", new { id = note.AuthorId });
        }
    }
}
