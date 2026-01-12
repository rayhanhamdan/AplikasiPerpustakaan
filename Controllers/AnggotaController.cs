using AplikasiPerpustakaan.Models;
using Microsoft.AspNetCore.Mvc;

namespace AplikasiPerpustakaan.Controllers
{
    public class AnggotaController : Controller
    {
        private readonly AppDbContext _context;

        public AnggotaController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.Anggota.ToList());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Anggota anggota)
        {
            if (!ModelState.IsValid)
            {
                return View(anggota);
            }

            _context.Anggota.Add(anggota);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }


        public IActionResult Edit(int id)
        {
            var anggota = _context.Anggota.Find(id);
            if (anggota == null) return NotFound();
            return View(anggota);
        }


        [HttpPost]
        [HttpPost]
        public IActionResult Edit(Anggota anggota)
        {
            if (!ModelState.IsValid)
                return View(anggota);

            _context.Anggota.Update(anggota);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }


        public IActionResult Delete(int id)
        {
            var anggota = _context.Anggota.Find(id);
            if (anggota == null) return NotFound();

            _context.Anggota.Remove(anggota);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult ToggleStatus(int id)
        {
            var anggota = _context.Anggota.Find(id);
            if (anggota == null) return NotFound();

            anggota.Status = anggota.Status == "Aktif"
                ? "Nonaktif"
                : "Aktif";

            _context.SaveChanges();
            return RedirectToAction("Index");
        }

    }
}
