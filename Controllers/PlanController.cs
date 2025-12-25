using Microsoft.AspNetCore.Mvc;
using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace GymManagement.Controllers
{
    [Authorize]
    public class PlanController : Controller
    {
        private readonly ApplicationDbContext _db;
        public PlanController(ApplicationDbContext db) { _db = db; }

        public async Task<IActionResult> Index()
        {
            return View(await _db.MembershipPlans.ToListAsync());
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MembershipPlan model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.MembershipPlans.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var p = await _db.MembershipPlans.FindAsync(id);
            if (p == null) return NotFound();
            return View(p);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MembershipPlan model)
        {
            if (id != model.PlanID) return BadRequest();
            if (!ModelState.IsValid) return View(model);
            _db.MembershipPlans.Update(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var p = await _db.MembershipPlans.FindAsync(id);
            if (p == null) return NotFound();
            _db.MembershipPlans.Remove(p);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
