using Microsoft.AspNetCore.Mvc;
using VuonVienXuStoreManagement.Models;
using VuonVienXuStoreManagement.Service;

namespace VuonVienXuStoreManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ProductRepository _repo;

        public ProductController(IConfiguration config)
        {
            _repo = new ProductRepository(config);
        }

        // GET: api/product
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_repo.GetAll());
        }

        // GET: api/product/expiring
        [HttpGet("expiring")]
        public IActionResult GetExpiring()
        {
            return Ok(_repo.GetExpiring());
        }

        // POST: api/product
        [HttpPost]
        public IActionResult Create(SanPham sp)
        {
            if (_repo.Add(sp)) return Ok("Thêm thành công!");
            return BadRequest("Thất bại rồi!");
        }

        // DELETE: api/product/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (_repo.Delete(id)) return Ok("Xóa thành công!");
            return BadRequest("Xóa thất bại (có thể do ràng buộc dữ liệu)");
        }
    }
}