using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FreeFlowProject.Models;

namespace FreeFlowProject.Controllers
{
    public class ProjectController : Controller
    {
        private readonly AppDbContext _context;

        // Veritabanı bağlantısını buraya çektim
        public ProjectController(AppDbContext context)
        {
            _context = context;
        }

        // Projeleri listeleyecek ana sayfa (Index)
        public async Task<IActionResult> Index()
        {
            // Veritabanındaki projeleri listeleme ve sayfaya gönderme adımı
            var projects = await _context.Projects.ToListAsync();
            return View(projects);

        }

        // adim - 1 : boş ekleme sayfasını açan kısım
        public IActionResult Create()
        {
            return View();
        }

        // adim - 2 : sayfadaki butona basınca veriyi veritabanına kaydeden kısım
        [HttpPost]
        public async Task<IActionResult> Create(Project project)
        {
            if (ModelState.IsValid)
            {
                _context.Add(project);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index)); // Kaydedince listeye geri dön
            }
            return View(project);
        }
    }
}
