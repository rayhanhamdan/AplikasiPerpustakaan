namespace AplikasiPerpustakaan.Models
{
    public class Anggota
    {
        public int Id { get; set; }

        public string Nama { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string NoHp { get; set; } = string.Empty;

        public string Status { get; set; } = "Aktif";
    }
}
