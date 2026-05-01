using Microsoft.EntityFrameworkCore;
using VuonVienXuStoreManagement.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Đăng ký các dịch vụ
builder.Services.AddControllersWithViews();

// Cấu hình CORS (Cho phép React gọi vào Backend)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy => policy.WithOrigins("http://localhost:5173")
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});

// Cấu hình DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// 2. Cấu hình Pipeline (Middleware) - THỨ TỰ RẤT QUAN TRỌNG
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// Các file tĩnh (CSS, JS, v.v.)
app.MapStaticAssets();

app.UseRouting();

// CORS phải đặt sau Routing và trước Authorization
app.UseCors("AllowReactApp");

app.UseAuthorization();

// 3. Mapping Endpoints
app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();