using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Project.Data;
using Project.Models; 

namespace Project.Controllers 
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index() => View();
        public IActionResult About() => View();
        public IActionResult Contact() => View();
        public IActionResult Service() => View();

        public IActionResult Product()
        {
            var yasones = _context.YasoneDb.ToList();
            return View(yasones);
        }
    }
}
