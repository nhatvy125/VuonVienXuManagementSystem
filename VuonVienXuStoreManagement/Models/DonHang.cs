using System.ComponentModel.DataAnnotations;

namespace VuonVienXuStoreManagement.Models
{
    public class DonHang
    {
        [Key]
        public int MaDH { get; set; }
        public DateTime NgayDat { get; set; }
        public decimal TongTien { get; set; }
    }
}
