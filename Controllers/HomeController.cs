using Microsoft.AspNetCore.Mvc;
using AplikasiPerpustakaan.Models;

namespace AplikasiPerpustakaan.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.TotalBuku = _context.Buku.Count();
            ViewBag.TotalAnggota = _context.Anggota.Count();
            ViewBag.Dipinjam = _context.Peminjaman.Count(p => p.Status == "Dipinjam");
            ViewBag.Dikembalikan = _context.Peminjaman.Count(p => p.Status == "Dikembalikan");

            return View();
        }
    }
}
