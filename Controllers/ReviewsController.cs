
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WellBeingPharmacy.Data;
using WellBeingPharmacy.Models;

namespace WellBeingPharmacy.Controllers
{
    [Authorize]
    public class ReviewsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ReviewsController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Submit a new product review
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            int productId,
            int rating,
            string comment)
        {
            var userId = _userManager.GetUserId(User);

            if (userId == null)
            {
                return Challenge();
            }

            // Validate rating and comment
            if (rating < 1 || rating > 5 ||
                string.IsNullOrWhiteSpace(comment) ||
                comment.Trim().Length > 1000)
            {
                TempData["ReviewMessage"] =
                    "Please provide a valid rating and review.";

                return RedirectToAction(
                    "Details", "Shop",
                    new { id = productId });
            }

            // Check whether product exists
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == productId);

            if (product == null)
            {
                return NotFound();
            }

            // Prevent duplicate reviews
            var existingReview = await _context.Reviews
                .AnyAsync(r =>
                    r.ProductId == productId &&
                    r.UserId == userId);

            if (existingReview)
            {
                TempData["ReviewMessage"] =
                    "You have already reviewed this product.";

                return RedirectToAction(
                    "Details", "Shop",
                    new { id = productId });
            }

            var review = new Review
            {
                ProductId = productId,
                UserId = userId,
                Rating = rating,
                Comment = comment.Trim(),
                CreatedAt = DateTime.Now,
                IsApproved = false
            };

            _context.Reviews.Add(review);

            await _context.SaveChangesAsync();

            TempData["ReviewMessage"] =
                "Your review was submitted and is waiting for admin approval.";

            return RedirectToAction(
                "Details", "Shop",
                new { id = productId });
        }

        // Allow customers to delete their own reviews
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User);

            var review = await _context.Reviews
                .FirstOrDefaultAsync(r =>
                    r.Id == id &&
                    r.UserId == userId);

            if (review == null)
            {
                return NotFound();
            }

            int productId = review.ProductId;

            _context.Reviews.Remove(review);

            await _context.SaveChangesAsync();

            TempData["ReviewMessage"] =
                "Your review has been deleted.";

            return RedirectToAction(
                "Details", "Shop",
                new { id = productId });
        }
    }
}
