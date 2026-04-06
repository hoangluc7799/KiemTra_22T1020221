using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SolutionSV22T1020221.Admin;
using SolutionSV22T1020221.Admin.AppCodes;
using SolutionSV22T1020221.BusinessLayers;
using SolutionSV22T1020221.Models.Catalog;
using SolutionSV22T1020221.Models.Common;
using SolutionSV22T1020221.Models.Sales;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SolutionSV22T1020221.Admin.Controllers
{
    // [Authorize(Roles = $"{WebUserRoles.Sales}, {WebUserRoles.Administrator}")]
    public class OrderController : Controller
    {
        private const string SEARCH_PRODUCT = "search_product";

        // ==========================================
        // 1. QUẢN LÝ DANH SÁCH & CHI TIẾT
        // ==========================================

        public IActionResult Index() => View();

        // Trong OrderController.cs
        public async Task<IActionResult> Search(int status = 0, string dateFrom = "", string dateTo = "", string searchValue = "", int page = 1, int pageSize = 10)
        {
            var input = new OrderSearchInput()
            {
                Page = page,
                PageSize = pageSize,
                Status = status,
                // Sửa lại tên thuộc tính nếu Model của ông dùng DateFrom/DateTo
                FromTime = string.IsNullOrEmpty(dateFrom) ? (DateTime?)null : DateTime.ParseExact(dateFrom, "dd/MM/yyyy", null),
                ToTime = string.IsNullOrEmpty(dateTo) ? (DateTime?)null : DateTime.ParseExact(dateTo, "dd/MM/yyyy", null),
                SearchValue = searchValue ?? ""
            };

            var result = await SalesDataService.ListOrdersAsync(input);
            return PartialView("_SearchResult", result);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var order = await SalesDataService.GetOrderAsync(id);
            if (order == null) return RedirectToAction("Index");

            var details = await SalesDataService.ListDetailsAsync(id);
            ViewBag.Details = details;
            return View(order);
        }

        // ==========================================
        // 2. LẬP ĐƠN HÀNG MỚI (CREATE)
        // ==========================================

        public async Task<IActionResult> Create()
        {
            var userData = User.GetUserData();
            ViewBag.EmployeeName = userData?.DisplayName ?? "Người dùng hệ thống";

            // Nạp dữ liệu ban đầu cho Form
            var customerData = await PartnerDataService.ListCustomersAsync(new PaginationSearchInput { Page = 1, PageSize = 1000 });
            ViewBag.CustomerList = customerData.DataItems;
            ViewBag.ProvinceList = await SelectListHelper.Provinces();

            var input = ApplicationContext.GetSessionData<ProductSearchInput>(SEARCH_PRODUCT)
                        ?? new ProductSearchInput { Page = 1, PageSize = 5, SearchValue = "" };

            return View(input);
        }

        [HttpGet]
        public async Task<IActionResult> SearchProduct(ProductSearchInput input)
        {
            input.PageSize = 3;
            input.SearchValue ??= "";
            var result = await CatalogDataService.ListProductsAsync(input);
            ApplicationContext.SetSessionData(SEARCH_PRODUCT, input);
            return PartialView(result);
        }

        // ==========================================
        // 3. XỬ LÝ GIỎ HÀNG (SHOPPING CART)
        // ==========================================

        public IActionResult ShowCart() => PartialView(ShoppingCartHelper.GetShoppingCart());

        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> AddCartItem(OrderDetailViewInfo data) // Thêm async Task
        {
            if (data.ProductID <= 0 || data.Quantity <= 0)
                return Json(new { code = 0, mess = "Dữ liệu mặt hàng không hợp lệ" });

            // --- BỔ SUNG ĐOẠN NÀY ---
            // Lấy thông tin đầy đủ của sản phẩm từ Database
            var product = await CatalogDataService.GetProductAsync(data.ProductID);
            if (product != null)
            {
                data.ProductName = product.ProductName;
                data.Unit = product.Unit;
                // Nếu giá truyền lên từ form bằng 0, lấy luôn giá mặc định của sản phẩm
                if (data.SalePrice <= 0) data.SalePrice = product.Price;
            }
            // ------------------------

            ShoppingCartHelper.AddItemToCart(data);
            return Json(new { code = 1 });
        }

        [HttpGet]
        public IActionResult EditCartItem(int productId)
        {
            var item = ShoppingCartHelper.GetShoppingCart().FirstOrDefault(x => x.ProductID == productId);
            return item == null ? Content("Mặt hàng không có trong giỏ") : PartialView(item);
        }

        [HttpPost]
        public IActionResult UpdateCartItem(int productId, int quantity, decimal salePrice)
        {
            if (quantity <= 0) return Json(new { code = 0, mess = "Số lượng phải > 0" });
            ShoppingCartHelper.UpdateCartItem(productId, quantity, salePrice);
            return Json(new { code = 1 });
        }

        [HttpPost]
        public IActionResult DeleteCartItem(int productId)
        {
            ShoppingCartHelper.RemoveFromCart(productId);
            return Json(new { code = 1 });
        }

        [HttpGet]
        public IActionResult ClearCart() => PartialView();

        [HttpPost]
        public IActionResult ConfirmClearCart()
        {
            ShoppingCartHelper.ClearCart();
            return Json(new { code = 1 });
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(Order data)
        {
            if (data.CustomerID <= 0 || string.IsNullOrWhiteSpace(data.DeliveryProvince))
                return Json(new { code = 0, mess = "Vui lòng chọn khách hàng và địa chỉ giao hàng" });

            var cart = ShoppingCartHelper.GetShoppingCart();
            if (cart.Count == 0) return Json(new { code = 0, mess = "Giỏ hàng đang trống" });

            var userData = User.GetUserData();
            data.EmployeeID = int.Parse(userData?.UserId ?? "1");
            data.OrderTime = DateTime.Now;
            data.Status = OrderStatusEnum.New;

            int orderId = await SalesDataService.AddOrderAsync(data);
            if (orderId > 0)
            {
                foreach (var item in cart)
                {
                    await SalesDataService.AddDetailAsync(new OrderDetail
                    {
                        OrderID = orderId,
                        ProductID = item.ProductID,
                        Quantity = item.Quantity,
                        SalePrice = item.SalePrice
                    });
                }
                ShoppingCartHelper.ClearCart();
                return Json(new { code = orderId });
            }
            return Json(new { code = 0, mess = "Lỗi lưu đơn hàng vào hệ thống" });
        }

        // ==========================================
        // 4. THAO TÁC TRẠNG THÁI (MODALS)
        // ==========================================

        // --- DUYỆT ĐƠN ---
        [HttpGet]
        public async Task<IActionResult> Accept(int id)
        {
            var order = await SalesDataService.GetOrderAsync(id);
            return order == null ? NotFound() : PartialView(order);
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmAccept(int id)
        {
            int employeeID = int.Parse(User.GetUserData()?.UserId ?? "1");
            bool result = await SalesDataService.AcceptOrderAsync(id, employeeID);
            return Json(result ? new { code = 1 } : new { code = 0, mess = "Không thể duyệt đơn này (Sai trạng thái?)" });
        }

        // --- GIAO HÀNG ---
        [HttpGet]
        public async Task<IActionResult> Shipping(int id)
        {
            ViewBag.OrderID = id;
            var shippers = await PartnerDataService.ListShippersAsync(new PaginationSearchInput { Page = 1, PageSize = 100 });
            return PartialView(shippers.DataItems);
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmShipping(int id, int shipperID)
        {
            if (shipperID <= 0) return Json(new { code = 0, mess = "Chưa chọn người giao hàng" });
            bool result = await SalesDataService.ShipOrderAsync(id, shipperID);
            return Json(result ? new { code = 1 } : new { code = 0, mess = "Lỗi xác nhận giao hàng" });
        }

        // --- HOÀN TẤT ---
        [HttpGet]
        public IActionResult Finish(int id) => PartialView(id);

        [HttpPost]
        public async Task<IActionResult> ConfirmFinish(int id)
        {
            bool result = await SalesDataService.FinishOrderAsync(id);
            return Json(result ? new { code = 1 } : new { code = 0, mess = "Không thể hoàn tất đơn này" });
        }

        // --- CÁC THAO TÁC KHÁC ---
        // Hiển thị form xác nhận từ chối
        public IActionResult Reject(int id)
        {
            // Bạn chỉ cần truyền id qua để modal biết đang từ chối đơn nào
            return PartialView(id);
        }

        // Hiển thị form xác nhận hủy
        public IActionResult Cancel(int id)
        {
            return PartialView(id);
        }

        // Hiển thị form xác nhận xóa
        public IActionResult Delete(int id)
        {
            return PartialView(id);
        }
        // --- TỪ CHỐI ---
        [HttpPost]
        // --- TỪ CHỐI ĐƠN HÀNG ---
        // --- XÁC NHẬN TỪ CHỐI ---
        [HttpPost]

        public async Task<IActionResult> ConfirmReject(int id)
        {
            // Lấy ID nhân viên từ User Data (giống hàm ConfirmAccept)
            int employeeID = int.Parse(User.GetUserData()?.UserId ?? "1");

            // Truyền đủ 2 tham số: id đơn hàng và id nhân viên thực hiện từ chối
            bool result = await SalesDataService.RejectOrderAsync(id, employeeID);

            if (result)
                return Json(new { code = 1 });

            return Json(new { code = 0, mess = "Không thể từ chối đơn này (Sai trạng thái hoặc không có quyền)" });
        }

        // --- XÁC NHẬN HỦY ---
        [HttpPost]
        public async Task<IActionResult> ConfirmCancel(int id)
        {
            bool result = await SalesDataService.CancelOrderAsync(id);
            return Json(result ? new { code = 1 } : new { code = 0, mess = "Không thể hủy đơn này" });
        }

        // --- XÁC NHẬN XÓA ---
        [HttpPost]
        public async Task<IActionResult> ConfirmDelete(int id)
        {
            bool result = await SalesDataService.DeleteOrderAsync(id);
            return Json(result ? new { code = 1 } : new { code = 0, mess = "Không thể xóa đơn hàng (Đơn đã có dữ liệu liên quan hoặc sai trạng thái)" });
        }

        [HttpGet]
        public async Task<IActionResult> GetCustomerInfo(int id)
        {
            var customer = await PartnerDataService.GetCustomerAsync(id);
            return customer == null ? NotFound() : Json(new
            {
                contactName = customer.ContactName,
                email = customer.Email,
                address = customer.Address
            });
        }

        [Route("Order/UpdateQuantity/{id}")]
        public async Task<IActionResult> UpdateQuantity(int id, int productId, int quantity)
        {
            if (quantity <= 0) return RedirectToAction("Detail", new { id = id });

            // BƯỚC QUAN TRỌNG: Lấy thông tin chi tiết cũ để lấy lại cái giá (SalePrice)
            var currentDetail = await SalesDataService.GetDetailAsync(id, productId);
            if (currentDetail == null) return RedirectToAction("Detail", new { id = id });

            // Tạo object mới với số lượng mới nhưng giữ nguyên giá cũ
            var data = new OrderDetail()
            {
                OrderID = id,
                ProductID = productId,
                Quantity = quantity,
                SalePrice = currentDetail.SalePrice // Gán lại giá cũ ở đây, không nó sẽ về 0
            };

            bool result = await SalesDataService.UpdateDetailAsync(data);

            if (!result)
            {
                TempData["Error"] = "Không thể cập nhật số lượng.";
            }

            return RedirectToAction("Detail", new { id = id });
        }
    }


}