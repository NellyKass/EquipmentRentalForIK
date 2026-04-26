using EquipmentRental.Constants;
using EquipmentRental.Data;
using EquipmentRental.Data.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EquipmentRental.Controllers
{
    public class RentalRequestItemsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RentalRequestItemsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Списък с артикулите към конкретна заявка
        public async Task<IActionResult> Details(int requestId)
        {
            // Използваме твоя DbSet: RentalRequestItems
            var items = await _context.RentalRequestItems
                .Include(ri => ri.EquipmentItem) // Навигационното свойство от твоя модел
                .Where(ri => ri.RentalRequestId == requestId)
                .ToListAsync();

            ViewBag.RequestId = requestId;
            return View(items);
        }

        // 2. Редактиране на количеството на конкретен артикул в заявка
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditQuantity(int requestId, int equipmentId, int newQuantity)
        {
            var item = await _context.RentalRequestItems
                .FirstOrDefaultAsync(ri => ri.RentalRequestId == requestId && ri.EquipmentItemId == equipmentId);

            if (item == null) return NotFound();

            // Проверка на статуса на основната заявка (не може да се редактира, ако е Одобрена/Отказана)
            var request = await _context.RentalRequests.FindAsync(requestId);
            if (request.Status != ValidationConstants.RentalRequest.StatusPending)
            {
                return BadRequest("Не можете да променяте артикули в приключена заявка.");
            }

            // Валидация на количеството спрямо твоите константи (1 - 1000)
            if (newQuantity >= ValidationConstants.RentalRequestItem.MinRequestedQuantity &&
                newQuantity <= ValidationConstants.RentalRequestItem.MaxRequestedQuantity)
            {
                item.RequestedQuantity = newQuantity;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Details), new { requestId });
        }

        // 3. Премахване на артикул от заявка
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveItem(int requestId, int equipmentId)
        {
            var item = await _context.RentalRequestItems
                .FirstOrDefaultAsync(ri => ri.RentalRequestId == requestId && ri.EquipmentItemId == equipmentId);

            if (item != null)
            {
                _context.RentalRequestItems.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Details), new { requestId });
        }
    }
}
