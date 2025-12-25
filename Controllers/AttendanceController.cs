using GymManagement.Data;
using GymManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    [Authorize]
    public class AttendanceController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AttendanceController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================== TODAY LIST ==================
        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;

            var attendance = await _context.Attendance
                .Include(a => a.Member)
                .Where(a => a.CheckIn.Date == today)
                .OrderByDescending(a => a.CheckIn)
                .ToListAsync();

            ViewBag.Members = await _context.GymMembers
                .OrderBy(m => m)
                .ToListAsync();

            return View(attendance);
        }

        // ================== CHECK IN ==================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckIn(int memberId)
        {
            var today = DateTime.Today;

            var alreadyCheckedIn = await _context.Attendance
                .AnyAsync(a =>
                    a.MemberID == memberId &&
                    a.CheckIn.Date == today &&
                    a.CheckOut == null);

            if (!alreadyCheckedIn)
            {
                _context.Attendance.Add(new Attendance
                {
                    MemberID = memberId,
                    CheckIn = DateTime.Now
                });

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // ================== CHECK OUT ==================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckOut(int id)
        {
            var attendance = await _context.Attendance.FindAsync(id);

            if (attendance != null && attendance.CheckOut == null)
            {
                attendance.CheckOut = DateTime.Now;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
