using Microsoft.AspNetCore.Authentication.Cookies;
using SolutionSV22T1020221.BusinessLayer;

var builder = WebApplication.CreateBuilder(args);

// --- 1. Đăng ký các dịch vụ ---
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

// CẤU HÌNH AUTHENTICATION (THÊM ĐOẠN NÀY VÀO)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "SolutionSV22T1020221.Auth";
        options.LoginPath = "/Account/Login"; // Nếu chưa login mà vào trang cấm sẽ đá về đây
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    });

// Cấu hình Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// --- 2. Khởi tạo Business Service ---
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (!string.IsNullOrEmpty(connectionString))
{
    ProductService.Initialize(connectionString);
    AccountService.Initialize(connectionString);
    OrderService.Initialize(connectionString);
}

var app = builder.Build();

// --- 3. Cấu hình Middleware (THỨ TỰ CỰC KỲ QUAN TRỌNG) ---
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseSession(); // 1. Session trước

app.UseAuthentication(); // 2. Authentication (XÁC THỰC - PHẢI CÓ DÒNG NÀY)
app.UseAuthorization();  // 3. Authorization (ỦY QUYỀN)

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();