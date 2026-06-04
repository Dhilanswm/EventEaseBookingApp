// AI Assistance:
// Advanced filtering logic (event type, date range, venue availability) and
// the overlapping availability check were generated with the assistance of
// an AI language model (ChatGPT) and adapted for this project. All AI‑generated
// code was reviewed, tested, and integrated by me.

// Code Attribution
// Usage: CRUD scaffolding for Bookings, double‑booking validation, search functionality
// Author: Microsoft (scaffolding), adapted from workshop examples (overlap check)
// Link: https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation?view=aspnetcore-8.0
// Date Accessed: May 2026

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventEaseBookingApp.Data;
using EventEaseBookingApp.Models;

namespace EventEaseBookingApp.Controllers
{
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Bookings with search + advanced filters
        public async Task<IActionResult> Index(string searchString, int? eventTypeId, DateTime? startDate, DateTime? endDate, bool? showAvailableOnly)
        {
            var bookings = _context.Bookings
                .Include(b => b.Venue)
                .Include(b => b.Event)
                    .ThenInclude(e => e.EventType)
                .AsQueryable();

            // Search by Booking ID or Event Name
            if (!string.IsNullOrEmpty(searchString))
            {
                if (int.TryParse(searchString, out int bookingId))
                {
                    bookings = bookings.Where(b => b.BookingId == bookingId || b.Event.EventName.Contains(searchString));
                }
                else
                {
                    bookings = bookings.Where(b => b.Event.EventName.Contains(searchString));
                }
            }

            // Filter by Event Type
            if (eventTypeId.HasValue && eventTypeId > 0)
            {
                bookings = bookings.Where(b => b.Event.EventTypeId == eventTypeId);
            }

            // Filter by date range (event start/end)
            if (startDate.HasValue)
            {
                bookings = bookings.Where(b => b.Event.StartDate >= startDate);
            }
            if (endDate.HasValue)
            {
                bookings = bookings.Where(b => b.Event.EndDate <= endDate);
            }

            // Filter by venue availability: show only venues with NO overlapping booking in the selected date range
            if (showAvailableOnly == true && startDate.HasValue && endDate.HasValue)
            {
                var bookedVenueIds = await _context.Bookings
                    .Include(b => b.Event)
                    .Where(b => b.Event.StartDate < endDate && b.Event.EndDate > startDate)
                    .Select(b => b.VenueId)
                    .Distinct()
                    .ToListAsync();

                bookings = bookings.Where(b => !bookedVenueIds.Contains(b.VenueId));
            }
            else if (showAvailableOnly == true && (!startDate.HasValue || !endDate.HasValue))
            {
                ModelState.AddModelError(string.Empty, "Please select a date range to filter by availability.");
            }

            ViewData["CurrentFilter"] = searchString;
            ViewData["EventTypeId"] = new SelectList(_context.EventTypes, "EventTypeId", "TypeName", eventTypeId);
            ViewData["StartDate"] = startDate?.ToString("yyyy-MM-dd");
            ViewData["EndDate"] = endDate?.ToString("yyyy-MM-dd");
            ViewData["ShowAvailableOnly"] = showAvailableOnly ?? false;

            return View(await bookings.ToListAsync());
        }

        // GET: Bookings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var booking = await _context.Bookings
                .Include(b => b.Venue)
                .Include(b => b.Event)
                .FirstOrDefaultAsync(m => m.BookingId == id);
            if (booking == null) return NotFound();
            return View(booking);
        }

        // GET: Bookings/Create
        public IActionResult Create()
        {
            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "VenueName");
            ViewData["EventId"] = new SelectList(_context.Events, "EventId", "EventName");
            return View();
        }

        // POST: Bookings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BookingId,VenueId,EventId,BookingDate")] Booking booking)
        {
            if (ModelState.IsValid)
            {
                var eventEntity = await _context.Events.FindAsync(booking.EventId);
                if (eventEntity == null)
                {
                    ModelState.AddModelError("EventId", "Selected event does not exist.");
                    PopulateViewBags(booking);
                    return View(booking);
                }

                bool isDoubleBooked = await _context.Bookings
                    .Include(b => b.Event)
                    .AnyAsync(b =>
                        b.VenueId == booking.VenueId &&
                        b.Event.StartDate < eventEntity.EndDate &&
                        b.Event.EndDate > eventEntity.StartDate);

                if (isDoubleBooked)
                {
                    ModelState.AddModelError(string.Empty, "This venue is already booked during the event's scheduled time.");
                }
                else
                {
                    _context.Add(booking);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Booking created successfully!";
                    return RedirectToAction(nameof(Index));
                }
            }
            PopulateViewBags(booking);
            return View(booking);
        }

        // GET: Bookings/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();
            PopulateViewBags(booking);
            return View(booking);
        }

        // POST: Bookings/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BookingId,VenueId,EventId,BookingDate")] Booking booking)
        {
            if (id != booking.BookingId) return NotFound();

            if (ModelState.IsValid)
            {
                var eventEntity = await _context.Events.FindAsync(booking.EventId);
                if (eventEntity == null)
                {
                    ModelState.AddModelError("EventId", "Selected event does not exist.");
                    PopulateViewBags(booking);
                    return View(booking);
                }

                bool isDoubleBooked = await _context.Bookings
                    .Include(b => b.Event)
                    .AnyAsync(b =>
                        b.BookingId != booking.BookingId &&
                        b.VenueId == booking.VenueId &&
                        b.Event.StartDate < eventEntity.EndDate &&
                        b.Event.EndDate > eventEntity.StartDate);

                if (isDoubleBooked)
                {
                    ModelState.AddModelError(string.Empty, "This venue is already booked during the event's scheduled time (another booking conflicts).");
                }
                else
                {
                    try
                    {
                        _context.Update(booking);
                        await _context.SaveChangesAsync();
                        TempData["Success"] = "Booking updated successfully!";
                        return RedirectToAction(nameof(Index));
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!BookingExists(booking.BookingId))
                            return NotFound();
                        else
                            throw;
                    }
                }
            }
            PopulateViewBags(booking);
            return View(booking);
        }

        // GET: Bookings/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var booking = await _context.Bookings
                .Include(b => b.Venue)
                .Include(b => b.Event)
                .FirstOrDefaultAsync(m => m.BookingId == id);
            if (booking == null) return NotFound();
            return View(booking);
        }

        // POST: Bookings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Booking deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool BookingExists(int id)
        {
            return _context.Bookings.Any(e => e.BookingId == id);
        }

        private void PopulateViewBags(Booking booking)
        {
            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "VenueName", booking.VenueId);
            ViewData["EventId"] = new SelectList(_context.Events, "EventId", "EventName", booking.EventId);
        }
    }
}