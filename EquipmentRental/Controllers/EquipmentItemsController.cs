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
    public class EquipmentItemsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EquipmentItemsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Списък с оборудване и търсене по име
        public async Task<IActionResult> Index(string searchString)
        {
            // Използваме името на твоя DbSet от ApplicationDbContext
            var items = from e in _context.EquipmentItems
                        select e;

            if (!string.IsNullOrEmpty(searchString))
            {
                // Търсене по полето Name от твоя модел
                items = items.Where(s => s.Name.Contains(searchString));
            }

            return View(await items.ToListAsync());
        }

        // 2. Детайли за конкретен артикул
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var equipmentItem = await _context.EquipmentItems
                .FirstOrDefaultAsync(m => m.Id == id);

            if (equipmentItem == null) return NotFound();

            return View(equipmentItem);
        }

        // --- АДМИНИСТРАТИВНИ ПАНЕЛИ (Само за Admin) ---

        // 3. Създаване на нов артикул - GET
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // 4. Създаване на нов артикул - POST
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EquipmentItem equipmentItem)
        {
            // ModelState проверява автоматично твоите NameMaxLength(64) и Range(0, 10000)
            if (ModelState.IsValid)
            {
                _context.EquipmentItems.Add(equipmentItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(equipmentItem);
        }

        // 5. Редактиране - GET
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var equipmentItem = await _context.EquipmentItems.FindAsync(id);
            if (equipmentItem == null) return NotFound();

            return View(equipmentItem);
        }

        // 6. Редактиране - POST
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EquipmentItem equipmentItem)
        {
            if (id != equipmentItem.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(equipmentItem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EquipmentItemExists(equipmentItem.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(equipmentItem);
        }

        // 7. Изтриване - POST
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var equipmentItem = await _context.EquipmentItems.FindAsync(id);
            if (equipmentItem != null)
            {
                _context.EquipmentItems.Remove(equipmentItem);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool EquipmentItemExists(int id)
        {
            return _context.EquipmentItems.Any(e => e.Id == id);
        }
    }
}
