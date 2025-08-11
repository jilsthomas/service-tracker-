using Microsoft.AspNetCore.Mvc;
using HelpdeskModule.Data;
using HelpdeskModule.Models;
using System.Linq;

namespace HelpdeskModule.Controllers
{
    public class TestController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public TestController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Fetch all employees from the database
            var employees = _context.Employees.ToList();

            // Pass the data to the view
            return View(employees);
        }
    }
}