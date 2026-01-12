using Microsoft.EntityFrameworkCore;

namespace AplikasiPerpustakaan.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Buku> Buku { get; set; }
        public DbSet<Anggota> Anggota { get; set; }
        public DbSet<Peminjaman> Peminjaman { get; set; }
    }
}
