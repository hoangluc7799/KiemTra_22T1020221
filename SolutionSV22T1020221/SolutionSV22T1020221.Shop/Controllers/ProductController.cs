using Microsoft.AspNetCore.Mvc;
using SolutionSV22T1020221.BusinessLayer;
using SolutionSV22T1020221.Model.Catalog;

namespace SolutionSV22T1020221.Shop.Controllers
{
    public class ProductController : Controller
    {
        private const int PAGE_SIZE = 8; // Số sản phẩm mỗi trang

        public IActionResult Index(ProductSearchInput input)
        {
            if (input.Page <= 0) input.Page = 1;
            input.PageSize = PAGE_SIZE;

            int rowCount = 0;
            var data = ProductService.ListProducts(input, out rowCount);

            // Lưu các giá trị lọc vào ViewBag để hiển thị lại trên View
            ViewBag.CurrentPage = input.Page;
            ViewBag.RowCount = rowCount;
            ViewBag.SearchValue = input.SearchValue;
            ViewBag.CategoryID = input.CategoryID;

            // BỔ SUNG 2 DÒNG NÀY ĐỂ GIỮ KHOẢNG GIÁ
            ViewBag.MinPrice = input.MinPrice;
            ViewBag.MaxPrice = input.MaxPrice;

            ViewBag.Categories = ProductService.ListCategories();

            return View(data);
        }

        public IActionResult Details(int id)
        {
            // 1. Gọi hàm GetProduct từ ProductService mà bạn vừa viết
            var product = ProductService.GetProduct(id);

            // 2. Kiểm tra nếu không tìm thấy (trường hợp user tự gõ ID bậy trên URL)
            if (product == null)
            {
                return RedirectToAction("Index"); // Không thấy thì đá về trang danh sách
            }

            // 3. Trả về View cùng với dữ liệu của 1 sản phẩm đó
            return View(product);
        }

        public IActionResult Categories()
        {
            // Gọi Service lấy danh sách loại hàng
            var categories = ProductService.ListCategories();

            // Trả về View cùng với danh sách này
            return View(categories);
        }

    }
}
