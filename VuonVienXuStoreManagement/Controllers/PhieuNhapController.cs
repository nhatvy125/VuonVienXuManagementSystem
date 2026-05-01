using Microsoft.AspNetCore.Mvc;
using VuonVienXuStoreManagement.Data;
using VuonVienXuStoreManagement.Models;

namespace VuonVienXuStoreManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PhieuNhapController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PhieuNhapController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Lập phiếu nhập
        [HttpPost]
        public IActionResult Create(PhieuNhap pn)
        {
            _context.PhieuNhaps.Add(pn);
            _context.SaveChanges();
            return Ok(pn);
        }

        // 2. Thêm chi tiết nhập
        [HttpPost("AddDetail")]
        public IActionResult AddDetail(ChiTietPhieuNhap ct)
        {
            _context.ChiTietPhieuNhaps.Add(ct);
            _context.SaveChanges();
            return Ok(ct);
        }

        // 3. Cập nhật phiếu nhập
        [HttpPut("{id}")]
        public IActionResult Update(int id, PhieuNhap pn)
        {
            var old = _context.PhieuNhaps.Find(id);
            if (old == null) return NotFound();

            old.NgayNhap = pn.NgayNhap;
            old.NhaCungCap = pn.NhaCungCap;

            _context.SaveChanges();
            return Ok(old);
        }

        // 4. Xác nhận nhập hàng + tăng tồn kho
        [HttpPost("Confirm/{id}")]
        public IActionResult Confirm(int id)
        {
            var pn = _context.PhieuNhaps.Find(id);
            if (pn == null) return NotFound();

            var details = _context.ChiTietPhieuNhaps
                .Where(x => x.MaPN == id).ToList();

            foreach (var item in details)
            {
                var sp = _context.SanPhams.Find(item.MaSP);
                if (sp != null)
                {
                    sp.SoLuongTon += item.SoLuong;
                }
            }

            pn.DaXacNhan = true;
            _context.SaveChanges();

            return Ok("Đã nhập hàng");
        }
    }
}
