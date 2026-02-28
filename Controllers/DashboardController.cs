using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JuniorCollegeAdmissionSystem.Data;
using System.Linq;
using System.Threading.Tasks;

namespace JuniorCollegeAdmissionSystem.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var totalStudents = await _context.Students.CountAsync();
            var totalApplications = await _context.Applications.CountAsync();
            var approvedApplications = await _context.Applications.CountAsync(a => a.Status == Enums.ApplicationStatus.Approved);
            var pendingApplications = await _context.Applications.CountAsync(a => a.Status == Enums.ApplicationStatus.Pending);
            var seatsFilled = await _context.Courses
                .Select(c => new { c.Name, Filled = c.TotalSeats - c.AvailableSeats, c.TotalSeats })
                .ToListAsync();

            ViewBag.TotalStudents = totalStudents;
            ViewBag.TotalApplications = totalApplications;
            ViewBag.ApprovedApplications = approvedApplications;
            ViewBag.PendingApplications = pendingApplications;
            ViewBag.SeatsFilled = seatsFilled;
            return View();
        }
    }
}
