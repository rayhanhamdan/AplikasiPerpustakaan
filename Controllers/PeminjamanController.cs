using AplikasiPerpustakaan.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AplikasiPerpustakaan.Controllers
{
    public class PeminjamanController : Controller
    {
        private readonly AppDbContext _context;

        public PeminjamanController(AppDbContext context)
        {
            _context = context;
        }

        // ================= INDEX =================
        public IActionResult Index()
        {
            var data = _context.Peminjaman
                .Include(p => p.Anggota)
                .Include(p => p.Buku)
                .ToList();

            return View(data);
        }

        // ================= CREATE (GET) =================
        public IActionResult Create()
        {
            ViewBag.Anggota = _context.Anggota.ToList();
            ViewBag.Buku = _context.Buku.Where(b => b.Stok > 0).ToList();

            return View();
        }

        // ================= CREATE (POST) =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Peminjaman p)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Anggota = _context.Anggota.ToList();
                ViewBag.Buku = _context.Buku.ToList();
                return View(p);
            }

            var buku = _context.Buku.Find(p.BukuId);
            if (buku == null || buku.Stok <= 0)
            {
                ModelState.AddModelError("", "Stok buku habis");
                ViewBag.Anggota = _context.Anggota.ToList();
                ViewBag.Buku = _context.Buku.ToList();
                return View(p);
            }

            p.TanggalPinjam = DateTime.Now;
            p.Status = "Dipinjam";

            buku.Stok -= 1;

            _context.Peminjaman.Add(p);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // ================= KEMBALIKAN =================
        [HttpPost]
        public IActionResult Kembalikan(int id)
        {
            var p = _context.Peminjaman
                .Include(x => x.Buku)
                .FirstOrDefault(x => x.Id == id);

            if (p == null) return NotFound();

            p.Status = "Dikembalikan";
            p.TanggalKembali = DateTime.Now;
            p.Buku.Stok += 1;

            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
