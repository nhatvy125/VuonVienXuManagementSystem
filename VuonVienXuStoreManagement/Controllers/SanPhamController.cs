using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VuonVienXuStoreManagement.Data;
using VuonVienXuStoreManagement.Models;

namespace VuonVienXuStoreManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SanPhamController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SanPhamController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/SanPham
        [HttpGet]
        public IActionResult GetAll(string search, string loai)
        {
            var ds = _context.SanPhams.AsQueryable();

            if (!string.IsNullOrEmpty(search))
                ds = ds.Where(x => x.TenSP.Contains(search));

            if (!string.IsNullOrEmpty(loai))
                ds = ds.Where(x => x.LoaiSP == loai);

            return Ok(ds.ToList());
        }

        // GET: api/SanPham/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var sp = _context.SanPhams.Find(id);
            if (sp == null) return NotFound();

            return Ok(sp);
        }

        // POST: api/SanPham
        [HttpPost]
        public IActionResult Create([FromBody] SanPham sp)
        {
            _context.SanPhams.Add(sp);
            _context.SaveChanges();

            return Ok(sp);
        }

        // PUT: api/SanPham/5
        [HttpPut("{id}")]
        public IActionResult Edit(int id, [FromBody] SanPham sp)
        {
            if (id != sp.MaSP) return BadRequest();

            _context.Entry(sp).State = EntityState.Modified;
            _context.SaveChanges();

            return Ok(sp);
        }

        // DELETE: api/SanPham/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var sp = _context.SanPhams.Find(id);
            if (sp == null) return NotFound();

            _context.SanPhams.Remove(sp);
            _context.SaveChanges();

            return Ok();
        }
    }
}