using Login_RegisterPanel.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Login_RegisterPanel.Controllers
{
    public class StudentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {

            var students = await _context.Students.ToListAsync();
            ViewBag.IsAdmin = IsAdmin;
            return View(students);
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (!IsAdmin)
            {
                return Unauthorized();
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            if (!IsAdmin)
            {
                return Unauthorized();
            }

            if (ModelState.IsValid)
            {
                _context.Students.Add(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }
                                                                                                                                                                                                                                        
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdmin)
            {
                return Unauthorized();
            }

            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Student student)
        {
            if (!IsAdmin)
            {
                return Unauthorized();
            }

            if (ModelState.IsValid)
            {
                _context.Update(student);
                await _context.SaveChangesAsync();
                if (!_context.Students.Any(s => s.Id == student.Id))
                {
                    return NotFound();
                }

                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdmin)
                return Unauthorized();

            var student = await _context.Students.FirstOrDefaultAsync(s => s.Id == id);
            if (student == null)
                return NotFound();

            return View(student);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsAdmin)
                return Unauthorized();

            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // Helper to check if logged user is Admin
        private bool IsAdmin => HttpContext.Session.GetString("Role") == "Admin";
    }
}