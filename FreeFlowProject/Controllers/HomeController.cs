using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FreeFlowProject.Models;

namespace FreeFlowProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Veritabanýndaki tüm projeleri çekiyoruz
            var projects = await _context.Projects.ToListAsync();

            // Özet verileri hesaplýyoruz
            ViewBag.TotalProjects = projects.Count;
            ViewBag.TotalEarnings = projects.Sum(p => p.Fee);
            ViewBag.ActiveProjects = projects.Count(p => p.Status == "Devam Ediyor");

            return View();
        }
    }
}
