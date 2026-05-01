using Microsoft.AspNetCore.Mvc;
using VuonVienXuStoreManagement.Data;

namespace VuonVienXuStoreManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KhoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public KhoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("TonKho")]
        public IActionResult TonKho()
        {
            return Ok(_context.SanPhams.ToList());
        }

        [HttpGet("HetHang")]
        public IActionResult HetHang()
        {
            return Ok(_context.SanPhams
                .Where(x => x.SoLuongTon == 0).ToList());
        }

        [HttpGet("GanHetHan")]
        public IActionResult GanHetHan()
        {
            var date = DateTime.Today.AddDays(7);

            return Ok(_context.SanPhams
                .Where(x => x.HanSuDung <= date).ToList());
        }
    }
}