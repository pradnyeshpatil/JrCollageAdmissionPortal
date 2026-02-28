using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JuniorCollegeAdmissionSystem.Data;
using JuniorCollegeAdmissionSystem.Models;
using System.Threading.Tasks;

namespace JuniorCollegeAdmissionSystem.Controllers
{
    [Authorize(Roles = "Staff,Admin")]
    public class StudentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Students
        public async Task<IActionResult> Index()
        {
            return View(await _context.Students.ToListAsync());
        }

        // GET: Students/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            if (ModelState.IsValid)
            {
                // Prevent duplicate email
                if (await _context.Students.AnyAsync(s => s.Email == student.Email))
                {
                    ModelState.AddModelError("Email", "A student with this email already exists.");
                    return View(student);
                }
                _context.Add(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: Students/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();
            return View(student);
        }

        // POST: Students/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Student student)
        {
            if (id != student.Id) return NotFound();
            if (ModelState.IsValid)
            {
                var existing = await _context.Students.FindAsync(id);
                if (existing == null) return NotFound();
                // Prevent duplicate email on edit
                if (await _context.Students.AnyAsync(s => s.Email == student.Email && s.Id != id))
                {
                    ModelState.AddModelError("Email", "A student with this email already exists.");
                    return View(student);
                }
                existing.FullName = student.FullName;
                existing.FatherName = student.FatherName;
                existing.MotherName = student.MotherName;
                existing.DateOfBirth = student.DateOfBirth;
                existing.Gender = student.Gender;
                existing.Mobile = student.Mobile;
                existing.Email = student.Email;
                existing.Address = student.Address;
                existing.Category = student.Category;
                existing.TenthPercentage = student.TenthPercentage;
                existing.Board = student.Board;
                existing.SchoolName = student.SchoolName;
                existing.YearOfPassing = student.YearOfPassing;
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }
    }
}
