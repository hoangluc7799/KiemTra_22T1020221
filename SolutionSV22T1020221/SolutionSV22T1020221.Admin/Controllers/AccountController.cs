using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using SolutionSV22T1020221.Models.Security;
using SolutionSV22T1020221.Admin;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using SolutionSV22T1020221.DataLayers.Interfaces;
using System.Text.Json;

namespace SolutionSV22T1020221.Admin.Controllers
{
    public class AccountController : Controller
    {
       
        private readonly IUserAccountRepository _userAccountRepository;

        public AccountController(IUserAccountRepository userAccountRepository)
        {
            _userAccountRepository = userAccountRepository;
        }

        [Authorize]
        public IActionResult Index() => View();

        [HttpGet]
        [AllowAnonymous] 
        public IActionResult Login() => View();

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string username, string password)
        {
            // LOGIC 1: Kiểm tra rỗng
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("Error", "Vui lòng nhập đầy đủ thông tin");
                return View();
            }

            // LOGIC 2: Mã hóa mật khẩu
            string hashedPassword = CryptHelper.HashMD5(password);

            // LOGIC 3: Gọi Repository check DB
            var userAccount = await _userAccountRepository.AuthorizeAsync(username, hashedPassword);

            if (userAccount == null)
            {
                ModelState.AddModelError("Error", "Tên đăng nhập hoặc mật khẩu không đúng");
                return View();
            }

            // LOGIC 4: Tạo dữ liệu phiên đăng nhập
            var webUserData = new WebUserData()
            {
                UserId = userAccount.UserId,
                UserName = userAccount.UserName,
                DisplayName = userAccount.DisplayName,
                Email = userAccount.Email,
                Photo = userAccount.Photo,
                Roles = userAccount.RoleNames?.Split(',').ToList() ?? new List<string>()
            };


            string userDataJson = JsonSerializer.Serialize(webUserData);
            HttpContext.Session.SetString("UserData", userDataJson);

            // LOGIC 5: Đăng nhập vào hệ thống Cookie
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                webUserData.CreatePrincipal()
            );

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        [Authorize]
        [HttpGet]
        public IActionResult ChangePassword() => View();

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            // 1. Kiểm tra rỗng
            if (string.IsNullOrEmpty(oldPassword) || string.IsNullOrEmpty(newPassword))
            {
                ModelState.AddModelError("", "Vui lòng nhập đầy đủ thông tin.");
                return View();
            }

            // 2. Kiểm tra khớp mật khẩu mới
            if (newPassword != confirmPassword)
            {
                ModelState.AddModelError("", "Xác nhận mật khẩu mới không khớp.");
                return View();
            }

            // 3. Lấy thông tin user hiện tại từ Cookie/Session
            var userData = User.GetUserData();
            if (userData == null) return RedirectToAction("Login");

            // 4. Kiểm tra mật khẩu cũ có đúng không
            string hashedOld = CryptHelper.HashMD5(oldPassword);
            var user = await _userAccountRepository.AuthorizeAsync(userData.UserName, hashedOld);

            if (user == null)
            {
                ModelState.AddModelError("", "Mật khẩu cũ không chính xác.");
                return View();
            }

            // 5. Cập nhật mật khẩu mới
            string hashedNew = CryptHelper.HashMD5(newPassword);
            bool result = await _userAccountRepository.ChangePassword(userData.UserName, hashedNew);

            if (result)
            {
                TempData["Message"] = "Đổi mật khẩu thành công!";
                return View();
            }
            else
            {
                ModelState.AddModelError("", "Có lỗi xảy ra, vui lòng thử lại.");
                return View();
            }
        }

        public IActionResult AccessDenied()
        {
            ViewBag.Title = "Từ chối truy cập";
            return View();
        }
    }
}