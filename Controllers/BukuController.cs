using AplikasiPerpustakaan.Models;
using Microsoft.AspNetCore.Mvc;

namespace AplikasiPerpustakaan.Controllers
{
    public class BukuController : Controller
    {
        private readonly AppDbContext _context;

        public BukuController(AppDbContext context)
        {
            _context = context;
        }

        // DATA / KOLEKSI BUKU
        public IActionResult Index()
        {
            var data = _context.Buku.ToList();
            return View(data);
        }

        // FORM TAMBAH
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Buku buku)
        {
            if (ModelState.IsValid)
            {
                _context.Buku.Add(buku);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(buku);
        }

        public IActionResult Edit(int id)
        {
            var buku = _context.Buku.Find(id);
            return View(buku);
        }

        [HttpPost]
        public IActionResult Edit(Buku buku)
        {
            _context.Buku.Update(buku);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var buku = _context.Buku.Find(id);

            if (buku != null)
            {
                _context.Buku.Remove(buku);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

    }
}
