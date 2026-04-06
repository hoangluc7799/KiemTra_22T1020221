using SolutionSV22T1020221.Admin;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Globalization;
using SolutionSV22T1020221.DataLayers.Interfaces;
using SolutionSV22T1020221.DataLayer.SQLServer;

var builder = WebApplication.CreateBuilder(args);

// 1. Cấu hình Services
builder.Services.AddHttpContextAccessor();
builder.Services.AddControllersWithViews()
                .AddMvcOptions(option =>
                {
                    option.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
                });

// Cấu hình Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(option =>
                {
                    option.Cookie.Name = "LiteCommerce.Admin";
                    option.LoginPath = "/Account/Login";
                    option.AccessDeniedPath = "/Account/AccessDenied";
                    option.ExpireTimeSpan = TimeSpan.FromDays(7);
                    option.SlidingExpiration = true;
                    option.Cookie.HttpOnly = true;
                    option.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                });

// --- PHẦN SỬA 1: Thêm Cache cho Session ---
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(option =>
{
    option.IdleTimeout = TimeSpan.FromHours(2);
    option.Cookie.HttpOnly = true;
    option.Cookie.IsEssential = true;
});

// Đăng ký Repository
string connectionString = builder.Configuration.GetConnectionString("LiteCommerceDB")
    ?? throw new InvalidOperationException("ConnectionString 'LiteCommerceDB' not found.");

builder.Services.AddScoped<IUserAccountRepository>(provider =>
    new UserAccountRepository(connectionString));

var app = builder.Build();

// 2. Cấu hình Middleware Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();

// --- PHẦN SỬA 2: Thứ tự Middleware chuẩn ---
app.UseSession();        // 1. Phải có Session trước
app.UseAuthentication(); // 2. Sau đó mới xác thực người dùng
app.UseAuthorization();  // 3. Cuối cùng mới phân quyền

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Cấu hình Culture
var cultureInfo = new CultureInfo("vi-VN");
CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

// Cấu hình Application Context & Business Layer
ApplicationContext.Configure(
    httpContextAccessor: app.Services.GetRequiredService<IHttpContextAccessor>(),
    webHostEnvironment: app.Services.GetRequiredService<IWebHostEnvironment>(),
    configuration: app.Configuration
);

SolutionSV22T1020221.BusinessLayer.Configuration.Initialize(connectionString);

app.Run();