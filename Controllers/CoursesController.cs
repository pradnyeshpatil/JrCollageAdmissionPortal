using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JuniorCollegeAdmissionSystem.Data;
using JuniorCollegeAdmissionSystem.Models;
using System.Threading.Tasks;
using System.Diagnostics;

namespace JuniorCollegeAdmissionSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CoursesController : Controller
    {
        private readonly ApplicationDbContext _context;
        public CoursesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Courses
        public async Task<IActionResult> Index()
        {
            return View(await _context.Courses.ToListAsync());
        }

        // GET: Courses/Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Course course)
        {
            Console.WriteLine("POST Create Course hit");
            Console.WriteLine("ModelState valid: " + ModelState.IsValid);

            if (ModelState.IsValid)
            {
                course.AvailableSeats = course.TotalSeats;
                _context.Add(course);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            foreach (var err in errors)
            {
                Console.WriteLine("Validation error: " + err);
            }

            return View(course);
        }
        // GET: Courses/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound();
            return View(course);
        }

        // POST: Courses/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Course course)
        {
            if (id != course.Id) return NotFound();
            if (ModelState.IsValid)
            {
                var existing = await _context.Courses.FindAsync(id);
                if (existing == null) return NotFound();
                // Only allow increasing/decreasing TotalSeats if it doesn't violate AvailableSeats
                if (course.TotalSeats < (existing.TotalSeats - existing.AvailableSeats))
                {
                    ModelState.AddModelError("TotalSeats", "TotalSeats cannot be less than seats already filled.");
                    return View(course);
                }
                existing.Name = course.Name;
                existing.TotalSeats = course.TotalSeats;
                existing.CutoffPercentage = course.CutoffPercentage;
                existing.AcademicYear = course.AcademicYear;
                // Adjust AvailableSeats if TotalSeats increased
                existing.AvailableSeats = course.TotalSeats - (existing.TotalSeats - existing.AvailableSeats);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(course);
        }

        // GET: Courses/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound();
            return View(course);
        }

        // POST: Courses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course != null)
            {
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
