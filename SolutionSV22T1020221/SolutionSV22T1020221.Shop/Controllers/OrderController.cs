using Microsoft.AspNetCore.Mvc;
using SolutionSV22T1020221.BusinessLayer;
using SolutionSV22T1020221.Model.Sales;
using SolutionSV22T1020221.Model.Account; // Thêm để dùng lớp UserAccount
using SolutionSV22T1020221.Shop.AppCodes;

namespace SolutionSV22T1020221.Shop.Controllers
{
    public class OrderController : Controller
    {
        // Hiển thị trang nhập thông tin giao hàng
        public IActionResult Checkout()
        {
            var cart = HttpContext.Session.GetJson<List<CartItem>>("MyCart");
            if (cart == null || cart.Count == 0) return RedirectToAction("Index", "Cart");

            return View(cart);
        }

        // Xử lý lưu đơn hàng vào DB
        [HttpPost]
        [HttpPost]
        public IActionResult PlaceOrder(string deliveryProvince, string deliveryAddress)
        {
            // Log hoặc Debug ở đây để kiểm tra: 
            // Console.WriteLine(deliveryProvince); 

            var cart = HttpContext.Session.GetJson<List<CartItem>>("MyCart");
            if (cart == null || cart.Count == 0) return RedirectToAction("Index", "Product");

            var user = HttpContext.Session.GetJson<UserAccount>("UserSession");
            if (user == null) return RedirectToAction("Login", "Account");

            var order = new Order
            {
                CustomerID = user.CustomerID,
                OrderTime = DateTime.Now,
                // Dùng Trim() để xóa khoảng trắng thừa và ?? để tránh null
                DeliveryProvince = deliveryProvince?.Trim() ?? "",
                DeliveryAddress = deliveryAddress?.Trim() ?? "",
                EmployeeID = 1,
                Status = 1
            };

            var details = cart.Select(item => new OrderDetail
            {
                ProductID = item.ProductID,
                Quantity = item.Quantity,
                SalePrice = item.Price
            }).ToList();

            int orderID = OrderService.PlaceOrder(order, details);

            if (orderID > 0)
            {
                HttpContext.Session.Remove("MyCart");
                return View("Success", orderID);
            }

            return RedirectToAction("Checkout");
        }

        // Xem lịch sử đơn hàng (Chức năng 10)
        public IActionResult History()
        {
            // LẤY THÔNG TIN USER TỪ SESSION
            var user = HttpContext.Session.GetJson<UserAccount>("UserSession");
            if (user == null) return RedirectToAction("Login", "Account");

            // SỬA: Lấy đúng ID của người đang login để xem lịch sử của chính họ
            int customerID = user.CustomerID;

            var data = OrderService.GetHistory(customerID);
            return View(data);
        }
    }


}