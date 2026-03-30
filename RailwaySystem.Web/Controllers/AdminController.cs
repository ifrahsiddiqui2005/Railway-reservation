using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RailwaySystem.Web.Data;
using RailwaySystem.Web.Models;

namespace RailwaySystem.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            ViewBag.StationCount = await _context.Stations.CountAsync();
            ViewBag.TrainCount = await _context.Trains.CountAsync();
            ViewBag.BookingCount = await _context.Reservations.CountAsync();
            ViewBag.UserCount = await _context.Users.CountAsync();
            
            var recentBookings = await _context.Reservations
                .Include(r => r.User)
                .Include(r => r.Train)
                .OrderByDescending(r => r.BookingDate)
                .Take(5)
                .ToListAsync();
                
            return View(recentBookings);
        }

        // Station Management
        public async Task<IActionResult> Stations() => View(await _context.Stations.ToListAsync());

        [HttpPost]
        public async Task<IActionResult> AddStation(Station station)
        {
            if (ModelState.IsValid)
            {
                _context.Add(station);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Stations));
            }
            return View("Stations", await _context.Stations.ToListAsync());
        }

        // Train Management
        public async Task<IActionResult> Trains()
        {
            ViewBag.Routes = await _context.Routes.ToListAsync();
            return View(await _context.Trains.Include(t => t.Route).ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> AddTrain(Train train)
        {
            if (ModelState.IsValid)
            {
                _context.Add(train);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Trains));
            }
            return RedirectToAction(nameof(Trains));
        }

        // Fare Rules
        public async Task<IActionResult> FareRules() => View(await _context.FareRules.ToListAsync());

        [HttpPost]
        public async Task<IActionResult> UpdateFareRule(FareRule rule)
        {
            if (ModelState.IsValid)
            {
                _context.Update(rule);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(FareRules));
        }
        
        // Routes
        public async Task<IActionResult> Routes() => View(await _context.Routes.ToListAsync());

        [HttpPost]
        public async Task<IActionResult> AddRoute(RouteMaster route)
        {
            if (ModelState.IsValid)
            {
                _context.Add(route);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Routes));
        }

        [HttpPost]
        public async Task<IActionResult> SeedFareRules()
        {
            if (!_context.FareRules.Any())
            {
                _context.FareRules.AddRange(new List<FareRule>
                {
                    new FareRule { ClassType = "AC1", BaseFare = 500, PerKmRate = 3.5m },
                    new FareRule { ClassType = "AC2", BaseFare = 300, PerKmRate = 2.5m },
                    new FareRule { ClassType = "AC3", BaseFare = 200, PerKmRate = 1.8m },
                    new FareRule { ClassType = "Sleeper", BaseFare = 100, PerKmRate = 0.8m },
                    new FareRule { ClassType = "General", BaseFare = 50, PerKmRate = 0.4m }
                });
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(FareRules));
        }

        public async Task<IActionResult> Transactions()
        {
            var transactions = await _context.Reservations
                .Include(r => r.User)
                .OrderByDescending(r => r.BookingDate)
                .ToListAsync();
            return View(transactions);
        }
    }
}
