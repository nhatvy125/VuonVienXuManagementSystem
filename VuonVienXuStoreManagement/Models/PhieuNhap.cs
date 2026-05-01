using System.ComponentModel.DataAnnotations;

namespace VuonVienXuStoreManagement.Models
{
    public class PhieuNhap
    {
        [Key]
        public int MaPN { get; set; }

        public DateTime NgayNhap { get; set; }

        public string NhaCungCap { get; set; }

        public bool DaXacNhan { get; set; } = false;
    }
}
