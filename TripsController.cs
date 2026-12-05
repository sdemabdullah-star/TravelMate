using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TravelMate.Data;
using TravelMate.Helpers;
using TravelMate.Models;

namespace TravelMate.Controllers
{
    [RequireLogin]
    public class TripsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TripsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int CurrentUserId
        {
            get { return HttpContext.Session.GetInt32("UserId") ?? 0; }
        }

        // ---------------- READ + SEARCH ----------------

        public async Task<IActionResult> Index(string search)
        {
            var query = _context.Trips.Where(t => t.UserId == CurrentUserId);

            if (!string.IsNullOrWhiteSpace(search))
            {
                string term = search.Trim();
                query = query.Where(t => t.Destination.Contains(term));
            }

            var trips = await query.OrderBy(t => t.StartDate).ToListAsync();

            ViewBag.Search = search;

            // COOKIE: last destination the user planned
            ViewBag.LastDestination = Request.Cookies["LastDestination"];

            // SESSION: number of trips added during this login session
            ViewBag.AddedThisSession = HttpContext.Session.GetInt32("TripsAdded") ?? 0;

            return View(trips);
        }

        // ---------------- CREATE ----------------

        [HttpGet]
        public IActionResult Create(string destination)
        {
            var trip = new Trip
            {
                Destination = destination,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(7),
                Travelers = 1
            };
            return View(trip);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Destination,StartDate,EndDate,Travelers,Budget")] Trip trip)
        {
            if (trip.EndDate < trip.StartDate)
            {
                ModelState.AddModelError("EndDate", "End date must be after start date!");
            }

            if (!ModelState.IsValid)
            {
                return View(trip);
            }

            trip.Destination = trip.Destination.Trim();
            trip.UserId = CurrentUserId;

            _context.Trips.Add(trip);
            await _context.SaveChangesAsync();

            // COOKIE: remember the last destination
            Response.Cookies.Append("LastDestination", trip.Destination, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(30),
                HttpOnly = true,
                IsEssential = true
            });

            // SESSION: count trips added in this session
            int added = HttpContext.Session.GetInt32("TripsAdded") ?? 0;
            HttpContext.Session.SetInt32("TripsAdded", added + 1);

            TempData["Success"] = "Your trip has been saved successfully!";
            return RedirectToAction("Index");
        }

        // ---------------- UPDATE ----------------

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var trip = await _context.Trips.FirstOrDefaultAsync(t => t.Id == id && t.UserId == CurrentUserId);
            if (trip == null)
            {
                return NotFound();
            }
            return View(trip);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Destination,StartDate,EndDate,Travelers,Budget")] Trip updated)
        {
            var trip = await _context.Trips.FirstOrDefaultAsync(t => t.Id == id && t.UserId == CurrentUserId);
            if (trip == null)
            {
                return NotFound();
            }

            if (updated.EndDate < updated.StartDate)
            {
                ModelState.AddModelError("EndDate", "End date must be after start date!");
            }

            if (!ModelState.IsValid)
            {
                updated.Id = id;
                return View(updated);
            }

            trip.Destination = updated.Destination.Trim();
            trip.StartDate = updated.StartDate;
            trip.EndDate = updated.EndDate;
            trip.Travelers = updated.Travelers;
            trip.Budget = updated.Budget;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Trip updated successfully!";
            return RedirectToAction("Index");
        }

        // ---------------- DELETE ----------------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var trip = await _context.Trips.FirstOrDefaultAsync(t => t.Id == id && t.UserId == CurrentUserId);
            if (trip != null)
            {
                _context.Trips.Remove(trip);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Trip deleted.";
            }
            return RedirectToAction("Index");
        }
    }
}
