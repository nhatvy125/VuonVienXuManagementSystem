using System.ComponentModel.DataAnnotations;

namespace VuonVienXuStoreManagement.Models
{
    public class ChiTietPhieuNhap
    {
        [Key]
        public int Id { get; set; }
        public int MaPN { get; set; }
        public int MaSP { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGiaNhap { get; set; }
    }
}
