using Microsoft.AspNetCore.Mvc;
using VuonVienXuStoreManagement.Data;
using VuonVienXuStoreManagement.Models;

namespace VuonVienXuStoreManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DonHangController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DonHangController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Tạo đơn hàng
        [HttpPost]
        public IActionResult Create(DonHang dh)
        {
            _context.DonHangs.Add(dh);
            _context.SaveChanges();
            return Ok(dh);
        }

        // 2. Thêm chi tiết đơn hàng
        [HttpPost("AddDetail")]
        public IActionResult AddDetail(ChiTietDonHang ct)
        {
            var sp = _context.SanPhams.Find(ct.MaSP);
            if (sp == null) return NotFound();

            if (sp.SoLuongTon < ct.SoLuong)
                return BadRequest("Không đủ hàng");

            sp.SoLuongTon -= ct.SoLuong;

            _context.ChiTietDonHangs.Add(ct);
            _context.SaveChanges();

            return Ok(ct);
        }

        // 3. Tính tổng tiền
        [HttpPost("TinhTong/{id}")]
        public IActionResult TinhTong(int id)
        {
            var dh = _context.DonHangs.Find(id);
            if (dh == null) return NotFound();

            dh.TongTien = _context.ChiTietDonHangs
                .Where(x => x.MaDH == id)
                .Sum(x => x.SoLuong * x.DonGia);

            _context.SaveChanges();

            return Ok(dh.TongTien);
        }

        // 4. Xuất hóa đơn
        [HttpGet("HoaDon/{id}")]
        public IActionResult HoaDon(int id)
        {
            var dh = _context.DonHangs.Find(id);
            if (dh == null) return NotFound();

            var ct = _context.ChiTietDonHangs
                .Where(x => x.MaDH == id).ToList();

            return Ok(new { DonHang = dh, ChiTiet = ct });
        }
    }
}
