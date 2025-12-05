using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class UserMVCController : Controller
    {
        private readonly ApplicationDbContext _db;

        public UserMVCController(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _db.Users
                .Include(u => u.Region)
                .Include(u => u.Role)
                .ToListAsync();

            return View(users);
        }

        // CREATE GET
        public IActionResult Create()
        {
            ViewBag.Regions = _db.Regions.ToList();
            ViewBag.Roles = _db.Roles.ToList();
            return View();
        }

        // CREATE POST
        [HttpPost]
        public async Task<IActionResult> Create(User user)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Regions = _db.Regions.ToList();
                ViewBag.Roles = _db.Roles.ToList();
                return View(user);
            }

            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // EDIT GET
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null) return NotFound();

            ViewBag.Regions = _db.Regions.ToList();
            ViewBag.Roles = _db.Roles.ToList();

            return View(user);
        }

        // EDIT POST
        [HttpPost]
        public async Task<IActionResult> Edit(User user)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Regions = _db.Regions.ToList();
                ViewBag.Roles = _db.Roles.ToList();
                return View(user);
            }

            _db.Users.Update(user);
            await _db.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // DELETE GET
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _db.Users
                .Include(u => u.Region)
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.userId == id);

            if (user == null) return NotFound();

            return View(user);
        }

        // DELETE POST
        [HttpPost, ActionName("DeleteConfirmed")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null) return NotFound();

            _db.Users.Remove(user);
            await _db.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}
