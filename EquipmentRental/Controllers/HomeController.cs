using EquipmentRental.Constants;
using EquipmentRental.Data;
using EquipmentRental.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace EquipmentRental.Controllers
{
    /// <summary>
    /// Начален контролер — показва обобщена информация за администратора.
    /// </summary>
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Ако е администратор, зареждаме статистика за началната страница
            if (User.IsInRole("Admin"))
            {
                ViewBag.UserCount = await _context.Users.CountAsync();
                ViewBag.EquipmentCount = await _context.EquipmentItems.CountAsync();
                ViewBag.RequestCount = await _context.RentalRequests.CountAsync();
                ViewBag.PendingCount = await _context.RentalRequests
                    .CountAsync(r => r.Status == ValidationConstants.RentalRequest.StatusPending);
            }

            return View();
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
