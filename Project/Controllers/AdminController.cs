using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;

namespace Project.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // Ana Sayfa (GET)
        public async Task<IActionResult> Index()
        {
            var items = await _context.YasoneDb.ToListAsync();
            return View(items);
        }

        // Yeni Ekleme Sayfası (GET)
        public IActionResult Create()
        {
            return View();
        }

        // Yeni Ürün Kaydetme (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Yasone model)
        {
            if (ModelState.IsValid)
            {
                _context.YasoneDb.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // Düzenleme Sayfası (GET)
        public async Task<IActionResult> Edit(int? id)
        {
            var item = await _context.YasoneDb.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        // Güncelleme (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Yasone model)
        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.YasoneDb.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // Silme Sayfası (GET)
        public async Task<IActionResult> Delete(int? id)
        {
            var item = await _context.YasoneDb.FirstOrDefaultAsync(x => x.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        // Silme Onayı (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.YasoneDb.FindAsync(id);
            if (item != null)
            {
                
                _context.YasoneDb.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
