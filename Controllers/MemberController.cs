using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using GymManagement.Data;
using GymManagement.Models;

namespace GymManagement.Controllers
{
    [Authorize]
    public class MemberController : Controller
    {
       
        private readonly ApplicationDbContext _db;
        public MemberController(ApplicationDbContext db) { _db = db; }

        // GET: /Member
        public async Task<IActionResult> Index()
        {
            var list = await _db.GymMembers.OrderByDescending(m => m.JoinDate).ToListAsync();
            return View(list);
        }

        // GET: /Member/Create
        public IActionResult Create() => View();

        // POST: /Member/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GymMember model)
        {
            var errors = ModelState.Values
                              .SelectMany(v => v.Errors)
                              .Select(e => e.ErrorMessage)
                              .ToList();

            Console.WriteLine("Model Errors:");
            foreach (var e in errors)
                Console.WriteLine(e);

            if (!ModelState.IsValid) return View(model);
            _db.GymMembers.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Member/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var mem = await _db.GymMembers.FindAsync(id);
            if (mem == null) return NotFound();
            return View(mem);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, GymMember model)
        {
            if (id != model.MemberID) return BadRequest();
            if (!ModelState.IsValid) return View(model);
            _db.GymMembers.Update(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var mem = await _db.GymMembers.FindAsync(id);
            if (mem == null) return NotFound();
            return View(mem);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var mem = await _db.GymMembers.FindAsync(id);
            if (mem == null) return NotFound();
            _db.GymMembers.Remove(mem);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
