using System.Collections.Generic;
using SolutionSV22T1020221.Models.Sales;

//ở order controller
namespace SolutionSV22T1020221.Admin.AppCodes
{
    /// <summary>
    /// Lớp cung cấp các hàm tiện ích đến giỏ hàng 
    /// (giỏ hàng lưu trong session)
    /// </summary>
    public static class ShoppingCartHelper
    {
        /// <summary>
        /// Tên biến để lưu giỏ hàng trong session
        /// </summary>
        private const string CART = "Shopping_Cart";

        /// <summary>
        /// Lấy giỏ hàng từ Session
        /// </summary>
        public static List<OrderDetailViewInfo> GetShoppingCart()
        {
            var cart = ApplicationContext.GetSessionData<List<OrderDetailViewInfo>>(CART);
            if (cart == null)
            {
                cart = new List<OrderDetailViewInfo>();
                ApplicationContext.SetSessionData(CART, cart);
            }
            return cart;
        }

        public static OrderDetailViewInfo? GetCartItem (int productID)
        {
            var cart = GetShoppingCart();
            var item = cart.Find(m => m.ProductID == productID);
            return item;
        }

        /// <summary>
        /// Thêm mặt hàng vào giỏ
        /// </summary>
        public static void AddItemToCart(OrderDetailViewInfo data)
        {
            var cart = GetShoppingCart();

            // Kiểm tra xem mặt hàng đã tồn tại chưa (giả sử so sánh theo ProductID)
            var existsItem = cart.Find(m => m.ProductID == data.ProductID);
            if (existsItem != null)
            {
                existsItem.Quantity += data.Quantity;
                existsItem.SalePrice += data.SalePrice;// Tăng số lượng nếu đã có
            }
            else
            {
                cart.Add(data); // Thêm mới nếu chưa có
            }
            ApplicationContext.SetSessionData(CART, cart);
        }

        /// <summary>
        /// Xóa một mặt hàng khỏi giỏ theo ID sản phẩm
        /// </summary>
        public static void RemoveFromCart(int productId)
        {
            var cart = GetShoppingCart();
            var index = cart.FindIndex(m => m.ProductID == productId);
            if(index >= 0)
            {
                cart.RemoveAt(index);
            ApplicationContext.SetSessionData(CART, cart);
            }
        }

        /// <summary>
        /// Xóa sạch giỏ hàng
        /// </summary>
        public static void ClearCart()
        {
            ApplicationContext.SetSessionData(CART, new List<OrderDetailViewInfo>());
        }

        /// <summary>
        /// Cập nhật số lượng và giá bán của sản phẩm
        /// </summary>
        /// <param name="productID"></param>
        /// <param name="quantity"></param>
        /// <param name="salePrice"></param>

        public static void UpdateCartItem(int productID, int quantity, decimal salePrice)
        {
            var cart = GetShoppingCart();
            var exitsItem = cart.Find(m => m.ProductID == productID);
            if(exitsItem != null)
            {
                exitsItem.Quantity = quantity;
                exitsItem.SalePrice = salePrice;

                ApplicationContext.SetSessionData(CART, cart);
            }
        }
    }
}