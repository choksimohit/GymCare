using GymManagement.Data;
using GymManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    [Authorize]
    public class MemberMembershipController : Controller
    {
        private readonly ApplicationDbContext _db;
        public MemberMembershipController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var data = await _db.MemberMemberships
                                .Include(m => m.GymMember)
                                .Include(m => m.MembershipPlan)
                                .ToListAsync();
            return View(data);
        }

        public IActionResult Create()
        {
            // Members for dropdown
            ViewBag.Members = _db.GymMembers
                .Select(m => new SelectListItem
                {
                    Value = m.MemberID.ToString(),
                    Text = m.FirstName + " " + m.LastName
                })
                .ToList();

            // Plans for dropdown with duration
            ViewBag.Plans = _db.MembershipPlans
                .Select(p => new
                {
                    Id = p.PlanID,
                    Name = p.PlanName,
                    Duration = p.DurationMonths
                })
                .ToList();

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MemberMembership model)
        {
            Console.WriteLine($"MemberID = {model.MemberID}, PlanID = {model.PlanID}");

            foreach (var err in ModelState.Values.SelectMany(v => v.Errors))
                Console.WriteLine(err.ErrorMessage);

            if (!ModelState.IsValid)
            {
                ViewBag.Members = _db.GymMembers.ToList();
                ViewBag.Plans = _db.MembershipPlans.ToList();
                return View(model);
            }

            _db.MemberMemberships.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var m = await _db.MemberMemberships.FindAsync(id);
            if (m == null) return NotFound();

            ViewBag.Members = _db.GymMembers
                             .Select(x => new SelectListItem
                             {
                                 Value = x.MemberID.ToString(),
                                 Text = x.FirstName + " " + x.LastName,
                                 Selected = (x.MemberID == m.MemberID)
                             })
                             .ToList();
            ViewBag.Plans = _db.MembershipPlans
                .Select(x => new
                {
                    Id = x.PlanID,
                    Name = x.PlanName,
                    Duration = x.DurationMonths,
                    Selected = (x.PlanID == m.PlanID)
                })
                .ToList();


            return View(m);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(MemberMembership model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Members = _db.GymMembers.ToList();
                ViewBag.Plans = _db.MembershipPlans.ToList();
                return View(model);
            }

            _db.MemberMemberships.Update(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var data = await _db.MemberMemberships.FindAsync(id);
            if (data == null) return NotFound();

            _db.MemberMemberships.Remove(data);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
