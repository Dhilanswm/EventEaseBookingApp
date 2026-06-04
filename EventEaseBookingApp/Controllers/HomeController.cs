// AI Assistance:
// Dashboard statistics (counts, upcoming events, recent bookings) and
// ViewBag population logic were generated with the assistance of an
// AI language model (ChatGPT) and adapted for this project. All AI‑generated
// code was reviewed, tested, and integrated by me.

using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventEaseBookingApp.Data;
using EventEaseBookingApp.Models;

namespace EventEaseBookingApp.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        // Dashboard statistics
        ViewBag.TotalVenues = _context.Venues.Count();
        ViewBag.TotalEvents = _context.Events.Count();
        ViewBag.TotalBookings = _context.Bookings.Count();

        // Upcoming events (next 7 days)
        var upcomingEvents = _context.Events
            .Where(e => e.StartDate > DateTime.Now && e.StartDate < DateTime.Now.AddDays(7))
            .OrderBy(e => e.StartDate)
            .Take(5)
            .ToList();
        ViewBag.UpcomingEventsCount = upcomingEvents.Count();
        ViewBag.UpcomingEvents = upcomingEvents;

        // Recent bookings (last 5)
        var recentBookings = _context.Bookings
            .Include(b => b.Event)
            .Include(b => b.Venue)
            .OrderByDescending(b => b.BookingDate)
            .Take(5)
            .ToList();
        ViewBag.RecentBookings = recentBookings;

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}