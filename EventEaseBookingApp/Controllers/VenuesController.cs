// Code Attribution
// Usage: CRUD scaffolding for Venues, image upload via BlobService, deletion restriction logic
// Author: Microsoft (scaffolding patterns), workshop guidance (deletion check)
// Link: https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-mvc-app/adding-model?view=aspnetcore-8.0
// Date Accessed: May 2026

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventEaseBookingApp.Data;
using EventEaseBookingApp.Models;
using EventEaseBookingApp.Services;

namespace EventEaseBookingApp.Controllers
{
    public class VenuesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly BlobStorageService _blobService;

        // Allowed image extensions
        private static readonly string[] _permittedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };

        public VenuesController(ApplicationDbContext context, BlobStorageService blobService)
        {
            _context = context;
            _blobService = blobService;
        }

        // GET: Venues
        public async Task<IActionResult> Index()
        {
            return View(await _context.Venues.ToListAsync());
        }

        // GET: Venues/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var venue = await _context.Venues.FirstOrDefaultAsync(m => m.VenueId == id);
            if (venue == null) return NotFound();
            return View(venue);
        }

        // GET: Venues/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Venues/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("VenueId,VenueName,Location,Capacity")] Venue venue, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null)
                {
                    // --- Step 2: Validate file type ---
                    var ext = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
                    if (string.IsNullOrEmpty(ext) || !_permittedExtensions.Contains(ext))
                    {
                        ModelState.AddModelError("imageFile", "Only image files (.jpg, .jpeg, .png, .gif, .bmp) are allowed.");
                        return View(venue);
                    }
                    // --- End of validation ---
                    venue.ImageUrl = await _blobService.UploadFileAsync(imageFile);
                }
                _context.Add(venue);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Venue created successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(venue);
        }

        // GET: Venues/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var venue = await _context.Venues.FindAsync(id);
            if (venue == null) return NotFound();
            return View(venue);
        }

        // POST: Venues/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("VenueId,VenueName,Location,Capacity,ImageUrl")] Venue venue, IFormFile? imageFile)
        {
            if (id != venue.VenueId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (imageFile != null)
                    {
                        // --- Step 2: Validate file type ---
                        var ext = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
                        if (string.IsNullOrEmpty(ext) || !_permittedExtensions.Contains(ext))
                        {
                            ModelState.AddModelError("imageFile", "Only image files (.jpg, .jpeg, .png, .gif, .bmp) are allowed.");
                            return View(venue);
                        }
                        // --- End of validation ---

                        // Delete old image if present
                        if (!string.IsNullOrEmpty(venue.ImageUrl))
                            await _blobService.DeleteFileAsync(venue.ImageUrl);
                        venue.ImageUrl = await _blobService.UploadFileAsync(imageFile);
                    }
                    _context.Update(venue);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Venue updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VenueExists(venue.VenueId))
                        return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(venue);
        }

        // GET: Venues/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var venue = await _context.Venues.FirstOrDefaultAsync(m => m.VenueId == id);
            if (venue == null) return NotFound();
            return View(venue);
        }

        // POST: Venues/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var venue = await _context.Venues.FindAsync(id);
            if (venue == null) return NotFound();

            // Check for active bookings
            bool hasBookings = await _context.Bookings.AnyAsync(b => b.VenueId == id);
            if (hasBookings)
            {
                TempData["Error"] = "Cannot delete venue because it has existing bookings.";
                return RedirectToAction(nameof(Index));
            }

            if (!string.IsNullOrEmpty(venue.ImageUrl))
                await _blobService.DeleteFileAsync(venue.ImageUrl);

            _context.Venues.Remove(venue);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Venue deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        private bool VenueExists(int id)
        {
            return _context.Venues.Any(e => e.VenueId == id);
        }
    }
}
