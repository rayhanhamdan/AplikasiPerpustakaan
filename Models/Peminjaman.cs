using System.ComponentModel.DataAnnotations;

namespace AplikasiPerpustakaan.Models
{
    public class Peminjaman
    {
        public int Id { get; set; }

        [Required]
        public int AnggotaId { get; set; }

        [Required]
        public int BukuId { get; set; }

        public DateTime TanggalPinjam { get; set; }

        public DateTime? TanggalKembali { get; set; }

        public string Status { get; set; } = "Dipinjam";

        public Anggota? Anggota { get; set; }
        public Buku? Buku { get; set; }
    }
}
