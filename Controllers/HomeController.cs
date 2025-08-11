using HelpdeskModule.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HelpdeskModule.Controllers
{
    public class HomeController : BaseController
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            var tickets = await _context.ServiceTrackers.ToListAsync();

            // Ticket counts
            var totalTickets = tickets.Count;
            var resolvedTickets = tickets.Count(t => t.Resolved == 'Y');
            var onHoldTickets = tickets.Count(t => t.Hold == 'Y');
            var pendingTickets = tickets.Count(t => t.Resolved == 'N' && t.Hold == 'N');

            // Group tickets by submission date
            var ticketsByDate = tickets
                .GroupBy(t => t.SubmissionDate.Date)
                .Select(g => new
                {
                    Date = g.Key.ToString("dd/MM/yyyy"),
                    Count = g.Count()
                })
                .OrderBy(g => g.Date)
                .ToList();

            // Group tickets by status
            var ticketsByStatus = tickets
                .GroupBy(t => t.Resolved == 'Y' ? "Resolved" : t.Hold == 'Y' ? "On Hold" : "Pending")
                .Select(g => new
                {
                    Status = g.Key,
                    Count = g.Count()
                })
                .ToList();

            // Pass data to the view
            ViewBag.TotalTickets = totalTickets;
            ViewBag.ResolvedTickets = resolvedTickets;
            ViewBag.OnHoldTickets = onHoldTickets;
            ViewBag.PendingTickets = pendingTickets;
            ViewBag.TicketsByDate = ticketsByDate;
            ViewBag.TicketsByStatus = ticketsByStatus;

            return View();
        }

        public IActionResult Error(int code)
        {
            ViewBag.StatusCode = code;
            return View("~/Views/Home/Error.cshtml");
        }
    }
}