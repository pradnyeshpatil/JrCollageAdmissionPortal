using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JuniorCollegeAdmissionSystem.Data;
using JuniorCollegeAdmissionSystem.Models;
using JuniorCollegeAdmissionSystem.Enums;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace JuniorCollegeAdmissionSystem.Controllers
{
    [Authorize(Roles = "Staff,Admin")]
    public class ApplicationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ApplicationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Applications
        public async Task<IActionResult> Index()
        {
            var applications = _context.Applications
                .Include(a => a.Student)
                .Include(a => a.Course);
            return View(await applications.ToListAsync());
        }

        // GET: Applications/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Students = await _context.Students.ToListAsync();
            ViewBag.Courses = await _context.Courses.ToListAsync();
            return View();
        }

        // POST: Applications/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Application application)
        {
            if (ModelState.IsValid)
            {
                var student = await _context.Students.FindAsync(application.StudentId);
                var course = await _context.Courses.FindAsync(application.CourseId);
                if (student == null || course == null)
                {
                    ModelState.AddModelError("", "Invalid student or course.");
                    return View(application);
                }
                if (student.TenthPercentage < course.CutoffPercentage)
                {
                    ModelState.AddModelError("", $"Student's 10th percentage is below course cutoff ({course.CutoffPercentage}%).");
                    return View(application);
                }
                if (course.AvailableSeats <= 0)
                {
                    ModelState.AddModelError("", "No seats available for this course.");
                    return View(application);
                }
                application.Status = ApplicationStatus.Pending;
                application.AppliedAt = DateTime.UtcNow;
                _context.Applications.Add(application);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Students = await _context.Students.ToListAsync();
            ViewBag.Courses = await _context.Courses.ToListAsync();
            return View(application);
        }

        // GET: Applications/Approve/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Approve(int? id)
        {
            if (id == null) return NotFound();
            var application = await _context.Applications
                .Include(a => a.Course)
                .FirstOrDefaultAsync(a => a.Id == id);
            if (application == null || application.Status != ApplicationStatus.Pending)
                return NotFound();
            if (application.Course.AvailableSeats <= 0)
                return BadRequest("No seats available.");
            application.Status = ApplicationStatus.Approved;
            application.ApprovedAt = DateTime.UtcNow;
            application.ApprovedBy = User.Identity.Name;
            application.Course.AvailableSeats -= 1;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Applications/Reject/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Reject(int? id)
        {
            if (id == null) return NotFound();
            var application = await _context.Applications.FindAsync(id);
            if (application == null || application.Status != ApplicationStatus.Pending)
                return NotFound();
            application.Status = ApplicationStatus.Rejected;
            application.ApprovedAt = DateTime.UtcNow;
            application.ApprovedBy = User.Identity.Name;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
