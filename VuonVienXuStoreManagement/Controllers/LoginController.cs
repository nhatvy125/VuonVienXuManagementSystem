using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using VuonVienXuStoreManagement.Models;

namespace VuonVienXuStoreManagement.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public LoginController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] Login request)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.Username) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Vui lòng nhập tài khoản và mật khẩu"
                });
            }

            string conn = _configuration.GetConnectionString("VuonVienXuStoreManagement");

            try
            {
                using (SqlConnection connect = new SqlConnection(conn))
                {
                    connect.Open();

                    string sql = @"SELECT COUNT(*) 
                                   FROM users
                                   WHERE username = @user
                                   AND password = @pass";

                    using (SqlCommand cmd = new SqlCommand(sql, connect))
                    {
                        cmd.Parameters.AddWithValue("@user", request.Username.Trim());
                        cmd.Parameters.AddWithValue("@pass", request.Password.Trim());

                        int count = (int)cmd.ExecuteScalar();

                        if (count > 0)
                        {
                            return Ok(new
                            {
                                success = true,
                                message = "Đăng nhập thành công"
                            });
                        }
                        else
                        {
                            return Unauthorized(new
                            {
                                success = false,
                                message = "Sai tài khoản hoặc mật khẩu"
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Lỗi kết nối: " + ex.Message
                });
            }
        }
    }
}
