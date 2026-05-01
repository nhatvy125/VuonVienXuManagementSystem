using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using VuonVienXuStoreManagement.Models;

namespace VuonVienXuStoreManagement.Service
{
    public class ProductRepository
    {
        private readonly string _connString;

        public ProductRepository(IConfiguration configuration)
        {
            // Lấy chuỗi kết nối từ appsettings.json
            _connString = configuration.GetConnectionString("DefaultConnection");
        }

        // 1. Lấy tất cả sản phẩm
        public List<SanPham> GetAll()
        {
            using (var db = new SqlConnection(_connString))
            {
                return db.Query<SanPham>("SELECT * FROM SanPham").ToList();
            }
        }

        // 2. Lấy sản phẩm sắp hết hạn (Gọi Procedure đã viết ở SQL)
        public List<SanPham> GetExpiring()
        {
            using (var db = new SqlConnection(_connString))
            {
                return db.Query<SanPham>("sp_GetExpiringProducts",
                       commandType: CommandType.StoredProcedure).ToList();
            }
        }

        // 3. Thêm sản phẩm mới
        public bool Add(SanPham sp)
        {
            using (var db = new SqlConnection(_connString))
            {
                string sql = @"INSERT INTO SanPham (TenSP, MaLoai, DonGia, SoLuongTon, HanSuDung, DonViTinh) 
                               VALUES (@TenSP, @MaLoai, @DonGia, @SoLuongTon, @HanSuDung, @DonViTinh)";
                return db.Execute(sql, sp) > 0;
            }
        }

        // 4. Xóa sản phẩm
        public bool Delete(int id)
        {
            using (var db = new SqlConnection(_connString))
            {
                return db.Execute("DELETE FROM SanPham WHERE MaSP = @id", new { id }) > 0;
            }
        }
    }
}