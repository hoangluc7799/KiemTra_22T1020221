using Microsoft.AspNetCore.Mvc;
using SolutionSV22T1020221.BusinessLayer;
using SolutionSV22T1020221.Model.Account;
using SolutionSV22T1020221.Shop.AppCodes; // Để gọi CryptHelper
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace SolutionSV22T1020221.Shop.Controllers
{
    public class AccountController : Controller
    {


        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginVM model)
        {
            if (!ModelState.IsValid) return View(model);

          
            string hashedPassword = CryptHelper.HashMD5(model.Password);

           
            var user = AccountService.Authorize(model.Email, hashedPassword);

            if (user == null)
            {
                ModelState.AddModelError("", "Email hoặc mật khẩu không chính xác.");
                return View(model);
            }

            // Lưu Session thông tin User
            HttpContext.Session.SetJson("UserSession", user);

            // Thiết lập Cookie Authentication
            var claims = new List<Claim> {
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim("CustomerID", user.CustomerID.ToString())
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Index()
        {
            var user = HttpContext.Session.GetJson<UserAccount>("UserSession");
            if (user == null) return RedirectToAction("Login");
            return View(user);
        }

        [HttpPost]
        public IActionResult UpdateProfile(UserAccount data, string? NewPassword)
        {
            var currentUser = HttpContext.Session.GetJson<UserAccount>("UserSession");
            if (currentUser == null) return RedirectToAction("Login");

            data.Email = currentUser.Email; // Không cho đổi email

            // THÊM: Xử lý logic mật khẩu mới
            string passwordToUpdate = "";
            if (!string.IsNullOrEmpty(NewPassword))
            {
                // Nếu nhập pass mới thì mã hóa nó trước khi lưu
                passwordToUpdate = CryptHelper.HashMD5(NewPassword);
            }
            else
            {
                // Nếu không nhập thì lấy lại pass cũ (đã là chuỗi hash) trong Session
                passwordToUpdate = currentUser.Password;
            }

            // SỬA: Truyền passwordToUpdate vào Service
            bool result = AccountService.Update(data, passwordToUpdate);

            if (result)
            {
                TempData["Message"] = "Cập nhật thông tin thành công!";

                // Cập nhật lại mật khẩu trong đối tượng data để lưu vào Session cho đồng bộ
                data.Password = passwordToUpdate;
                HttpContext.Session.SetJson("UserSession", data);
            }
            else
            {
                TempData["Error"] = "Có lỗi xảy ra, vui lòng thử lại.";
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(RegisterVM model)
        {
            // 1. Kiểm tra dữ liệu đầu vào
            if (!ModelState.IsValid) return View(model);

            // 2. Kiểm tra mật khẩu nhập lại có khớp không
            if (model.Password != model.ConfirmPassword)
            {
                ModelState.AddModelError("", "Mật khẩu nhập lại không khớp.");
                return View(model);
            }

            // 3. Kiểm tra xem Email đã tồn tại trong hệ thống chưa
            var existingUser = AccountService.Get(model.Email);
            if (existingUser != null)
            {
                ModelState.AddModelError("", "Email này đã được sử dụng bởi một tài khoản khác.");
                return View(model);
            }

            // 4. Mã hóa mật khẩu trước khi lưu vào DB
            string hashedPassword = CryptHelper.HashMD5(model.Password);

            // 5. Chuyển đổi từ RegisterVM sang UserAccount để lưu vào database
            var newUser = new UserAccount
            {
                FullName = model.FullName,
                Email = model.Email,
                Password = hashedPassword, // Lưu mật khẩu đã hash
                Phone = model.Phone,
                Address = model.Address,
                Province = model.Province ?? ""
            };

            // 6. Gọi Service để lưu vào Database
            int customerId = AccountService.Add(newUser);

            if (customerId > 0)
            {
                // Gán ID vừa sinh ra cho đối tượng user để lưu vào Session
                newUser.CustomerID = customerId;

                // --- TỰ ĐỘNG ĐĂNG NHẬP ---

                // Lưu Session
                HttpContext.Session.SetJson("UserSession", newUser);

                // Thiết lập Cookie Authentication
                var claims = new List<Claim> {
            new Claim(ClaimTypes.Name, newUser.FullName),
            new Claim(ClaimTypes.Email, newUser.Email),
            new Claim("CustomerID", newUser.CustomerID.ToString())
        };
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

                // Đăng ký xong, đăng nhập luôn và về trang chủ
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ModelState.AddModelError("", "Đăng ký không thành công, vui lòng thử lại sau.");
                return View(model);
            }
        }
    }
}