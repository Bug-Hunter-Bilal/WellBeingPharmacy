using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WellBeingPharmacy.Data;
using WellBeingPharmacy.Models;

namespace WellBeingPharmacy.Controllers
{
   [Authorize(Roles = "Admin")]
public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProductsController(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // Display all products
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .ToListAsync();

            return View(products);
        }

        // Display product creation form
        public async Task<IActionResult> Create()
        {
            await LoadCategories();
            return View();
        }

        // Save new product
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            Product product,
            IFormFile? imageFile)
        {
            if (imageFile != null && imageFile.Length > 0)
            {
                if (!IsValidImage(imageFile))
                {
                    ModelState.AddModelError(
                        "ImageUrl",
                        "Only JPG, JPEG, PNG and WEBP images up to 2 MB are allowed."
                    );
                }
            }

            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    product.ImageUrl = await SaveImage(imageFile);
                }

                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await LoadCategories();
            return View(product);
        }

        // Display product editing form
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            await LoadCategories();
            return View(product);
        }

        // Update existing product
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            Product product,
            IFormFile? imageFile)
        {
            if (id != product.Id)
                return NotFound();

            var existingProduct = await _context.Products.FindAsync(id);

            if (existingProduct == null)
                return NotFound();

            if (imageFile != null && imageFile.Length > 0)
            {
                if (!IsValidImage(imageFile))
                {
                    ModelState.AddModelError(
                        "ImageUrl",
                        "Only JPG, JPEG, PNG and WEBP images up to 2 MB are allowed."
                    );
                }
            }

            if (ModelState.IsValid)
            {
                existingProduct.Name = product.Name;
                existingProduct.Description = product.Description;
                existingProduct.Price = product.Price;
                existingProduct.StockQuantity = product.StockQuantity;
                existingProduct.CategoryId = product.CategoryId;

                if (imageFile != null && imageFile.Length > 0)
                {
                    string? oldImage = existingProduct.ImageUrl;

                    existingProduct.ImageUrl = await SaveImage(imageFile);

                    DeleteImage(oldImage);
                }

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await LoadCategories();
            return View(product);
        }

        // Display product deletion confirmation
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // Delete product
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product != null)
            {
                DeleteImage(product.ImageUrl);

                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // Load categories into dropdown
        private async Task LoadCategories()
        {
            ViewBag.Categories = new SelectList(
                await _context.Categories.ToListAsync(),
                "Id",
                "Name"
            );
        }

        // Check image extension and size
        private bool IsValidImage(IFormFile imageFile)
        {
            string extension = Path.GetExtension(imageFile.FileName)
                .ToLowerInvariant();

            string[] allowedExtensions =
            {
                ".jpg", ".jpeg", ".png", ".webp"
            };

            return allowedExtensions.Contains(extension)
                   && imageFile.Length <= 2 * 1024 * 1024;
        }

        // Save uploaded image
        private async Task<string> SaveImage(IFormFile imageFile)
        {
            string folderPath = Path.Combine(
                _environment.WebRootPath,
                "images",
                "products"
            );

            Directory.CreateDirectory(folderPath);

            string extension = Path.GetExtension(imageFile.FileName);
            string fileName = Guid.NewGuid().ToString() + extension;

            string filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            return "/images/products/" + fileName;
        }

        // Delete old product image
        private void DeleteImage(string? imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl))
                return;

            string fileName = Path.GetFileName(imageUrl);

            string filePath = Path.Combine(
                _environment.WebRootPath,
                "images",
                "products",
                fileName
            );

            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }
    }
}
