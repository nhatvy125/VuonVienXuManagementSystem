using System.ComponentModel.DataAnnotations;

namespace VuonVienXuStoreManagement.Models
{
    public class ChiTietDonHang
    {
        [Key]
        public int Id { get; set; }
        public int MaDH { get; set; }
        public int MaSP { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
    }
}
