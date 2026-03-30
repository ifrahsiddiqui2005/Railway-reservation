using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RailwaySystem.Web.Data;
using RailwaySystem.Web.Models;

namespace RailwaySystem.Web.Controllers
{
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BookingController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Search(string from, string to, DateTime? date)
        {
            var trains = await _context.Trains
                .Include(t => t.Route)
                .ToListAsync();
            
            // In a real system, we would filter by route and schedule
            // For this demo, we'll show all trains if no search is performed
            if (!string.IsNullOrEmpty(from) && !string.IsNullOrEmpty(to))
            {
                ViewBag.SearchPerformed = true;
                ViewBag.From = from;
                ViewBag.To = to;
                ViewBag.Date = date?.ToString("yyyy-MM-dd");
            }

            return View(trains);
        }

        [Authorize]
        public async Task<IActionResult> Book(int trainNo, string classType)
        {
            var train = await _context.Trains.FirstOrDefaultAsync(t => t.TrainNo == trainNo);
            var fareRule = await _context.FareRules.FirstOrDefaultAsync(f => f.ClassType == classType);
            
            if (train == null || fareRule == null) return RedirectToAction("Search");

            ViewBag.Train = train;
            ViewBag.FareRule = fareRule;
            ViewBag.ClassType = classType;
            
            return View();
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmBooking(int trainNo, string classType, List<PassengerDetail> passengers)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var train = await _context.Trains.FirstOrDefaultAsync(t => t.TrainNo == trainNo);
            var fareRule = await _context.FareRules.FirstOrDefaultAsync(f => f.ClassType == classType);
            
            // Generate PNR
            string pnr = new Random().Next(100000000, 999999999).ToString() + new Random().Next(0, 9).ToString();
            
            decimal totalFare = fareRule!.BaseFare * passengers.Count; // Simple calculation for demo

            var reservation = new Reservation
            {
                PNR = pnr,
                UserId = user.Id,
                TrainNo = trainNo,
                JourneyDate = DateTime.Now.AddDays(7), // Demo date
                Class = classType,
                TotalFare = totalFare,
                Status = "Confirmed",
                BookingDate = DateTime.Now
            };

            foreach (var p in passengers)
            {
                p.PNR = pnr;
                p.SeatNo = new Random().Next(1, 72).ToString();
                p.CoachNo = classType.Substring(0, 1) + new Random().Next(1, 5).ToString();
                reservation.Passengers.Add(p);
            }

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();

            return RedirectToAction("Ticket", new { pnr = pnr });
        }

        public async Task<IActionResult> Ticket(string pnr)
        {
            var ticket = await _context.Reservations
                .Include(r => r.Train)
                .Include(r => r.Passengers)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.PNR == pnr);

            if (ticket == null) return NotFound();

            return View(ticket);
        }

        public async Task<IActionResult> PNRStatus(string pnr)
        {
            if (string.IsNullOrEmpty(pnr)) return View();

            var ticket = await _context.Reservations
                .Include(r => r.Train)
                .Include(r => r.Passengers)
                .FirstOrDefaultAsync(r => r.PNR == pnr);

            ViewBag.Searched = true;
            return View(ticket);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CancelTicket(string pnr)
        {
            var ticket = await _context.Reservations.FirstOrDefaultAsync(r => r.PNR == pnr);
            if (ticket == null) return NotFound();

            ticket.Status = "Cancelled";
            
            var cancellation = new Cancellation
            {
                PNR = pnr,
                CancellationDate = DateTime.Now,
                CancellationFees = ticket.TotalFare * 0.2m,
                RefundAmount = ticket.TotalFare * 0.8m
            };

            _context.Cancellations.Add(cancellation);
            await _context.SaveChangesAsync();

            return RedirectToAction("PNRStatus", new { pnr = pnr });
        }
    }
}
