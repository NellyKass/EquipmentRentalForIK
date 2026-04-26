using EquipmentRental.Data;
using EquipmentRental.Data.Models;
using EquipmentRental.Models.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.Controllers
{
    /// <summary>
    /// Контролер за управление на потребители (само за администратори).
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Users — Списък с всички обикновени потребители
        public async Task<IActionResult> Index()
        {
            var usersFromDb = await _context.Users
                .Include(u => u.Role)
                .ToListAsync();

            var model = new UserFormIndexViewModel
            {
                Users = usersFromDb
            };

            return View(model);
        }

        // GET: Users/Create
        public IActionResult Create()
        {
            // Зареждаме само ролята "User" — администратори не могат да се създават тук
            ViewBag.Roles = _context.Roles.Where(r => r.Name != "Admin").ToList();
            return View();
        }

        // POST: Users/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserFormCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Проверка за уникалност на потребителското ime
                if (await _context.Users.AnyAsync(u => u.UserName == model.UserName))
                {
                    ModelState.AddModelError("UserName", "Това потребителско ime вече е заето.");
                    ViewBag.Roles = _context.Roles.Where(r => r.Name != "Admin").ToList();
                    return View(model);
                }

                var user = new User
                {
                    UserName = model.UserName,
                    Email = model.Email,
                    Password = model.Password, // В реална система: хеширайте паролата
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    RoleId = model.RoleId
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Roles = _context.Roles.Where(r => r.Name != "Admin").ToList();
            return View(model);
        }

        // GET: Users/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            var model = new UserFormEditViewModel
            {
                Id = user.Id,
                UserName = user.UserName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                RoleId = user.RoleId
            };

            ViewBag.Roles = _context.Roles.Where(r => r.Name != "Admin").ToList();
            return View(model);
        }

        // POST: Users/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UserFormEditViewModel model)
        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var user = await _context.Users.FindAsync(id);
                if (user == null) return NotFound();

                user.UserName = model.UserName;
                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.RoleId = model.RoleId;

                try
                {
                    _context.Update(user);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Users.Any(e => e.Id == id)) return NotFound();
                    else throw;
                }

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Roles = _context.Roles.Where(r => r.Name != "Admin").ToList();
            return View(model);
        }

        // GET: Users/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null) return NotFound();

            return View(user);
        }

        // POST: Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
