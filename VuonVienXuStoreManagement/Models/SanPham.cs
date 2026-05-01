using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VuonVienXuStoreManagement.Models
{
    public class SanPham
    {
        [Key]
        public int MaSP { get; set; }

        [Required(ErrorMessage = "Nhập tên sản phẩm")]
        public string TenSP { get; set; }

        [Required(ErrorMessage = "Nhập giá")]
        public decimal DonGia { get; set; }
        public int SoLuongTon { get; set; }
        public DateTime? HanSuDung { get; set; }
        public string LoaiSP { get; set; }
    }
}
