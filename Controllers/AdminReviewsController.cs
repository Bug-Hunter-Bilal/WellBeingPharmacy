
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WellBeingPharmacy.Data;

namespace WellBeingPharmacy.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminReviewsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminReviewsController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // Display all reviews
        public async Task<IActionResult> Index()
        {
            var reviews = await _context.Reviews
                .Include(r => r.Product)
                .OrderBy(r => r.IsApproved)
                .ThenByDescending(r => r.CreatedAt)
                .ToListAsync();

            return View(reviews);
        }

        // Approve a customer review
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var review = await _context.Reviews
                .FirstOrDefaultAsync(r => r.Id == id);

            if (review == null)
            {
                return NotFound();
            }

            review.IsApproved = true;

            await _context.SaveChangesAsync();

            TempData["AdminReviewMessage"] =
                "Review approved successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Reject an approved review
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            var review = await _context.Reviews
                .FirstOrDefaultAsync(r => r.Id == id);

            if (review == null)
            {
                return NotFound();
            }

            review.IsApproved = false;

            await _context.SaveChangesAsync();

            TempData["AdminReviewMessage"] =
                "Review rejected successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Permanently delete a review
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var review = await _context.Reviews
                .FirstOrDefaultAsync(r => r.Id == id);

            if (review == null)
            {
                return NotFound();
            }

            _context.Reviews.Remove(review);

            await _context.SaveChangesAsync();

            TempData["AdminReviewMessage"] =
                "Review deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
