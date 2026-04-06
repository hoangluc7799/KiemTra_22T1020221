using Microsoft.AspNetCore.Mvc;
using SolutionSV22T1020221.BusinessLayer;
using SolutionSV22T1020221.Model.Sales;
using SolutionSV22T1020221.Shop.AppCodes;


namespace SolutionSV22T1020221.Shop.Controllers
{
    public class CartController : Controller
    {
        private const string CART_KEY = "MyCart";

        // Xem giỏ hàng
        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetJson<List<CartItem>>(CART_KEY) ?? new List<CartItem>();
            return View(cart);
        }

        // Thêm sản phẩm vào giỏ
        // Thêm sản phẩm vào giỏ (Cập nhật để nhận số lượng từ trang chi tiết)
        public IActionResult AddToCart(int id, int quantity = 1)
        {
            var cart = HttpContext.Session.GetJson<List<CartItem>>(CART_KEY) ?? new List<CartItem>();

            var item = cart.FirstOrDefault(c => c.ProductID == id);
            if (item != null)
            {
                // Nếu có rồi thì cộng thêm số lượng người dùng vừa chọn
                item.Quantity += quantity;
            }
            else
            {
                var p = ProductService.GetProduct(id);
                if (p != null)
                {
                    cart.Add(new CartItem
                    {
                        ProductID = p.ProductID,
                        ProductName = p.ProductName,
                        Price = p.Price,
                        Image = p.Image,
                        Quantity = quantity // Lấy đúng số lượng từ form
                    });
                }
            }

            HttpContext.Session.SetJson(CART_KEY, cart);
            return RedirectToAction("Index");
        }

        // Xóa sản phẩm khỏi giỏ
        public IActionResult Remove(int id)
        {
            var cart = HttpContext.Session.GetJson<List<CartItem>>(CART_KEY);
            if (cart != null)
            {
                var item = cart.FirstOrDefault(c => c.ProductID == id);
                if (item != null) cart.Remove(item);
                HttpContext.Session.SetJson(CART_KEY, cart);
            }
            return RedirectToAction("Index");
        }

        // Cập nhật số lượng (dùng cho chức năng 7)
        public IActionResult UpdateQuantity(int id, int quantity)
        {
            var cart = HttpContext.Session.GetJson<List<CartItem>>(CART_KEY);
            if (cart != null && quantity > 0)
            {
                var item = cart.FirstOrDefault(c => c.ProductID == id);
                if (item != null) item.Quantity = quantity;
                HttpContext.Session.SetJson(CART_KEY, cart);
            }
            return RedirectToAction("Index");
        }

        // Xóa toàn bộ giỏ hàng
        public IActionResult Clear()
        {
           
            
             HttpContext.Session.Clear(); 
           

            return RedirectToAction("Index");
        }
    }
}