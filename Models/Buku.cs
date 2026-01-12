using System.ComponentModel.DataAnnotations;

namespace AplikasiPerpustakaan.Models
{
    public class Buku
    {
        public int Id { get; set; }

        [Required]
        public string Judul { get; set; } = string.Empty;

        [Required]
        public string Penulis { get; set; } = string.Empty;

        public int Tahun { get; set; }
        public int Stok { get; set; }
    }
}
