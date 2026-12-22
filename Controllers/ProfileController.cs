
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WellBeingPharmacy.Data;
using WellBeingPharmacy.Models;

namespace WellBeingPharmacy.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ProfileController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Display customer profile and saved addresses
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var profile = await _context.CustomerProfiles
                .Include(p => p.Addresses)
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null)
            {
                profile = new CustomerProfile
                {
                    UserId = userId!
                };
            }

            return View(profile);
        }

        // Save or update customer profile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(
            string fullName,
            string? phoneNumber)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrWhiteSpace(fullName) ||
                fullName.Length > 100 ||
                (phoneNumber?.Length > 20))
            {
                TempData["ProfileMessage"] =
                    "Please enter valid profile information.";

                return RedirectToAction(nameof(Index));
            }

            var profile = await _context.CustomerProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null)
            {
                profile = new CustomerProfile
                {
                    UserId = userId!,
                    FullName = fullName.Trim(),
                    PhoneNumber = phoneNumber?.Trim()
                };

                _context.CustomerProfiles.Add(profile);
            }
            else
            {
                profile.FullName = fullName.Trim();
                profile.PhoneNumber = phoneNumber?.Trim();
            }

            await _context.SaveChangesAsync();

            TempData["ProfileMessage"] =
                "Your profile has been saved successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Add a new delivery address
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddAddress(
            string addressTitle,
            string fullAddress,
            string? city,
            string? postalCode,
            bool isDefault = false)
        {
            var userId = _userManager.GetUserId(User);

            var profile = await _context.CustomerProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null)
            {
                TempData["AddressMessage"] =
                    "Please save your profile before adding an address.";

                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(addressTitle) ||
                string.IsNullOrWhiteSpace(fullAddress) ||
                addressTitle.Length > 100 ||
                fullAddress.Length > 300 ||
                (city?.Length > 100) ||
                (postalCode?.Length > 20))
            {
                TempData["AddressMessage"] =
                    "Please enter valid address information.";

                return RedirectToAction(nameof(Index));
            }

            var existingAddresses = await _context.CustomerAddresses
                .Where(a => a.CustomerProfileId == profile.Id)
                .ToListAsync();

            var address = new CustomerAddress
            {
                CustomerProfileId = profile.Id,
                AddressTitle = addressTitle.Trim(),
                FullAddress = fullAddress.Trim(),
                City = city?.Trim(),
                PostalCode = postalCode?.Trim(),
                IsDefault = isDefault || !existingAddresses.Any()
            };

            if (address.IsDefault)
            {
                foreach (var existingAddress in existingAddresses)
                {
                    existingAddress.IsDefault = false;
                }
            }

            _context.CustomerAddresses.Add(address);
            await _context.SaveChangesAsync();

            TempData["AddressMessage"] =
                "Delivery address added successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Edit an existing delivery address
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAddress(
            int id,
            string addressTitle,
            string fullAddress,
            string? city,
            string? postalCode)
        {
            var userId = _userManager.GetUserId(User);

            var address = await _context.CustomerAddresses
                .Include(a => a.CustomerProfile)
                .FirstOrDefaultAsync(a =>
                    a.Id == id &&
                    a.CustomerProfile!.UserId == userId);

            if (address == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(addressTitle) ||
                string.IsNullOrWhiteSpace(fullAddress) ||
                addressTitle.Length > 100 ||
                fullAddress.Length > 300 ||
                (city?.Length > 100) ||
                (postalCode?.Length > 20))
            {
                TempData["AddressMessage"] =
                    "Please enter valid address information.";

                return RedirectToAction(nameof(Index));
            }

            address.AddressTitle = addressTitle.Trim();
            address.FullAddress = fullAddress.Trim();
            address.City = city?.Trim();
            address.PostalCode = postalCode?.Trim();

            await _context.SaveChangesAsync();

            TempData["AddressMessage"] =
                "Delivery address updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Delete a delivery address
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAddress(int id)
        {
            var userId = _userManager.GetUserId(User);

            var address = await _context.CustomerAddresses
                .Include(a => a.CustomerProfile)
                .FirstOrDefaultAsync(a =>
                    a.Id == id &&
                    a.CustomerProfile!.UserId == userId);

            if (address == null)
            {
                return NotFound();
            }

            bool wasDefault = address.IsDefault;
            int profileId = address.CustomerProfileId;

            _context.CustomerAddresses.Remove(address);

            if (wasDefault)
            {
                var nextAddress = await _context.CustomerAddresses
                    .Where(a => a.CustomerProfileId == profileId &&
                                a.Id != id)
                    .OrderBy(a => a.Id)
                    .FirstOrDefaultAsync();

                if (nextAddress != null)
                {
                    nextAddress.IsDefault = true;
                }
            }

            await _context.SaveChangesAsync();

            TempData["AddressMessage"] =
                "Delivery address deleted successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Set an address as the default delivery address
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetDefaultAddress(int id)
        {
            var userId = _userManager.GetUserId(User);

            var address = await _context.CustomerAddresses
                .Include(a => a.CustomerProfile)
                .FirstOrDefaultAsync(a =>
                    a.Id == id &&
                    a.CustomerProfile!.UserId == userId);

            if (address == null)
            {
                return NotFound();
            }

            var addresses = await _context.CustomerAddresses
                .Where(a => a.CustomerProfileId ==
                            address.CustomerProfileId)
                .ToListAsync();

            foreach (var savedAddress in addresses)
            {
                savedAddress.IsDefault = savedAddress.Id == id;
            }

            await _context.SaveChangesAsync();

            TempData["AddressMessage"] =
                "Default delivery address updated successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
