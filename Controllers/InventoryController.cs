
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WellBeingPharmacy.Data;

namespace WellBeingPharmacy.Controllers
{
    [Authorize(Roles = "Admin")]
    public class InventoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InventoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display all products and their stock
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .OrderBy(p => p.StockQuantity)
                .ToListAsync();

            return View(products);
        }

        // Update product stock
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStock(
            int productId,
            int stockQuantity)
        {
            if (stockQuantity < 0 || stockQuantity > 100000)
            {
                TempData["InventoryMessage"] =
                    "Please enter a valid stock quantity.";

                return RedirectToAction(nameof(Index));
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == productId);

            if (product == null)
            {
                return NotFound();
            }

            product.StockQuantity = stockQuantity;

            await _context.SaveChangesAsync();

            TempData["InventoryMessage"] =
                $"Stock updated successfully for {product.Name}.";

            return RedirectToAction(nameof(Index));
        }
    }
}
