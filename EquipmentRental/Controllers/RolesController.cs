using EquipmentRental.Data;
using EquipmentRental.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EquipmentRental.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RolesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RolesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Списък с всички роли
        public async Task<IActionResult> Index()
        {
            // Използваме името на твоя DbSet: Roles
            var roles = await _context.Roles.ToListAsync();
            return View(roles);
        }

        // 2. Създаване на нова роля - GET
        public IActionResult Create()
        {
            return View();
        }

        // 3. Създаване на нова роля - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Role role)
        {
            if (ModelState.IsValid)
            {
                // Проверка дали роля с такова име вече съществува
                if (await _context.Roles.AnyAsync(r => r.Name == role.Name))
                {
                    ModelState.AddModelError("Name", "Тази роля вече съществува.");
                    return View(role);
                }

                _context.Roles.Add(role);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(role);
        }

        // 4. Редактиране на роля - GET
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var role = await _context.Roles.FindAsync(id);
            if (role == null) return NotFound();

            return View(role);
        }

        // 5. Редактиране на роля - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Role role)
        {
            if (id != role.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(role);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(role);
        }

        // 6. Изтриване на роля
        // ВНИМАНИЕ: Не трябва да се трие роля, която е присвоена на потребители!
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var role = await _context.Roles.FindAsync(id);

            // Проверка дали има потребители с тази роля преди изтриване
            bool hasUsers = await _context.Users.AnyAsync(u => u.RoleId == id);

            if (role != null && !hasUsers)
            {
                _context.Roles.Remove(role);
                await _context.SaveChangesAsync();
            }
            else if (hasUsers)
            {
                TempData["Error"] = "Не можете да изтриете роля, която е свързана с потребители!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
