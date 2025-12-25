using GymManagement.Data;
using GymManagement.Models.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{
  
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var today = DateTime.Today;
            var startOfMonth = new DateTime(today.Year, today.Month, 1);

            var model = new DashboardViewModel
            {
                TotalMembers = _context.GymMembers.Count(),

                ActiveMembers = _context.GymMembers
                    .Count(m => m.IsActive),

                ActiveSubscriptions = _context.MemberMemberships
                    .Count(s => s.EndDate >= today),

                ExpiringIn7Days = _context.MemberMemberships
                    .Count(s => s.EndDate >= today && s.EndDate <= today.AddDays(7)),

                TodayAttendance = _context.Attendance
                    .Count(a => a.CheckIn == today),

                MonthlyRevenue = _context.MemberMemberships
                    .Where(p => p.PaymentDate >= startOfMonth)
                    .Sum(p => (decimal?)p.AmountPaid) ?? 0
            };

            return View(model);
        }
    }

}
