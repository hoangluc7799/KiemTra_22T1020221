using Microsoft.AspNetCore.Mvc;
using SolutionSV22T1020221.Models.Catalog; // Chứa Product
using SolutionSV22T1020221.Models.Common;  // Chứa ProductSearchInput, PagedResult
using SolutionSV22T1020221.BusinessLayers;  // Chứa CatalogDataService
using SolutionSV22T1020221.BusinessLayer;   // Chứa PartnerDataService

namespace SolutionSV22T1020221.Admin.Controllers
{
    public class ProductController : Controller
    {
        private const int PAGE_SIZE = 10;

        public async Task<IActionResult> Index(ProductSearchInput input)
        {
            // 1. Khởi tạo mặc định nếu các giá trị số bị null/âm
            input.Page = input.Page <= 0 ? 1 : input.Page;
            input.PageSize = PAGE_SIZE;
            input.SearchValue = input.SearchValue ?? "";
            input.CategoryID = input.CategoryID < 0 ? 0 : input.CategoryID;
            input.SupplierID = input.SupplierID < 0 ? 0 : input.SupplierID;

            // 2. Lấy dữ liệu sản phẩm dựa trên bộ lọc
            var result = await CatalogDataService.ListProductsAsync(input);

            // 3. Load dữ liệu cho các dropdownlist (Categories, Suppliers)
            // Dùng hàm LoadDataForView bạn đã viết hoặc gọi trực tiếp:
            var categoryResult = await CatalogDataService.ListCategoriesAsync(new PaginationSearchInput { Page = 1, PageSize = 1000 });
            var supplierResult = await PartnerDataService.ListSuppliersAsync(new PaginationSearchInput { Page = 1, PageSize = 1000 });

            ViewBag.Categories = categoryResult.DataItems;
            ViewBag.Suppliers = supplierResult.DataItems;

            // 4. Truyền lại các giá trị lọc vào ViewBag để View giữ trạng thái hiển thị trên form
            ViewBag.CurrentCategoryID = input.CategoryID;
            ViewBag.CurrentSupplierID = input.SupplierID;
            ViewBag.CurrentMinPrice = input.MinPrice > 0 ? input.MinPrice.ToString() : "";
            ViewBag.CurrentMaxPrice = input.MaxPrice > 0 ? input.MaxPrice.ToString() : "";

            return View(result);
        }

        // Action hiển thị form thêm mới
        public async Task<IActionResult> Create()
        {
            ViewBag.Title = "Bổ sung mặt hàng mới";

            // Khởi tạo model mặc định
            var data = new Product()
            {
                ProductID = 0,
                IsSelling = true,
                Photo = "nophoto.png"
            };

            await LoadDataForView(); // Hàm này bạn đã viết để load Categories và Suppliers
            return View("Edit", data); // Dùng chung view Edit với chức năng cập nhật
        }

        public async Task<IActionResult> Edit(int id = 0)
        {
            ViewBag.Title = "Cập nhật mặt hàng";
            var data = await CatalogDataService.GetProductAsync(id);
            if (data == null) return RedirectToAction("Index");

            await LoadDataForView();
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Save(Product data)
        {
            // Kiểm tra tên mặt hàng đơn giản
            if (string.IsNullOrEmpty(data.ProductName))
                ModelState.AddModelError(nameof(data.ProductName), "Tên mặt hàng là bắt buộc");

            if (!ModelState.IsValid)
            {
                await LoadDataForView();
                return View("Edit", data);
            }

            if (data.ProductID == 0)
                await CatalogDataService.AddProductAsync(data);
            else
                await CatalogDataService.UpdateProductAsync(data);

            return RedirectToAction("Index");
        }

        private async Task LoadDataForView()
        {
            var categoryResult = await CatalogDataService.ListCategoriesAsync(new PaginationSearchInput { Page = 1, PageSize = 1000 });
            ViewBag.Categories = categoryResult.DataItems;

            var supplierResult = await PartnerDataService.ListSuppliersAsync(new PaginationSearchInput { Page = 1, PageSize = 1000 });
            ViewBag.Suppliers = supplierResult.DataItems;
        }

        // Giao diện xác nhận xóa (Không check IsUsed nữa)
        public async Task<IActionResult> Delete(int id)
        {
            var data = await CatalogDataService.GetProductAsync(id);
            if (data == null)
                return RedirectToAction("Index");

            return View(data);
        }

        // Xử lý xóa luôn
        [HttpPost]
        public async Task<IActionResult> ConfirmDelete(int productID)
        {
            await CatalogDataService.DeleteProductAsync(productID);
            return RedirectToAction("Index");
        }

        // Action hiển thị form để Thêm hoặc Sửa ảnh
        public async Task<IActionResult> Photo(int id, string method, long photoId = 0)
        {
            switch (method)
            {
                case "add":
                    ViewBag.Title = "Bổ sung ảnh cho mặt hàng";
                    var modelAdd = new ProductPhoto() { ProductID = id, PhotoID = 0, IsHidden = false, DisplayOrder = 1 };
                    return View(modelAdd);

                case "edit":
                    ViewBag.Title = "Cập nhật ảnh của mặt hàng";
                    var modelEdit = await CatalogDataService.GetPhotoAsync(photoId);
                    if (modelEdit == null) return RedirectToAction("Edit", new { id = id });
                    return View(modelEdit);

                case "delete":
                    // Xóa luôn không cần xác nhận (hoặc làm view xác nhận tùy ông)
                    await CatalogDataService.DeletePhotoAsync(photoId);
                    return RedirectToAction("Edit", new { id = id });

                default:
                    return RedirectToAction("Index");
            }
        }

        // Lưu dữ liệu ảnh (Add/Update)
        [HttpPost]
        public async Task<IActionResult> SavePhoto(ProductPhoto data)
        {
            if (string.IsNullOrEmpty(data.Photo)) data.Photo = "nophoto.png"; // Xử lý tạm ảnh rỗng

            if (data.PhotoID == 0)
                await CatalogDataService.AddPhotoAsync(data);
            else
                await CatalogDataService.UpdatePhotoAsync(data);

            return RedirectToAction("Edit", new { id = data.ProductID });
        }

        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> SavePhoto(ProductPhoto data, IFormFile? uploadPhoto)
        {
            // 1. Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(data.Description))
                ModelState.AddModelError(nameof(data.Description), "Vui lòng nhập mô tả cho ảnh");

            if (!ModelState.IsValid)
            {
                ViewBag.Title = data.PhotoID == 0 ? "Bổ sung ảnh" : "Cập nhật ảnh";
                return View("Photo", data);
            }

            // 2. Xử lý Upload file nếu có chọn file mới
            if (uploadPhoto != null)
            {
                // Tạo tên file không trùng: năm_tháng_ngày_giờ_phút_giây_tênfile
                string fileName = $"{DateTime.Now:yyyyMMddHHmmss}_{uploadPhoto.FileName}";

                // Đường dẫn lưu file: wwwroot/images/products/fileName
                string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products");
                if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath); // Tự tạo thư mục nếu chưa có

                string filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await uploadPhoto.CopyToAsync(stream);
                }

                // Gán tên file mới vào model để lưu xuống DB
                data.Photo = fileName;
            }

            // 3. Gọi Service để lưu vào Database
            if (data.PhotoID == 0)
            {
                // Nếu thêm mới mà không có ảnh thì để ảnh mặc định
                if (string.IsNullOrEmpty(data.Photo)) data.Photo = "nophoto.png";
                await CatalogDataService.AddPhotoAsync(data);
            }
            else
            {
                // Nếu là cập nhật, giữ nguyên ảnh cũ nếu không upload ảnh mới (data.Photo đã được giữ trong hidden field)
                await CatalogDataService.UpdatePhotoAsync(data);
            }

            return RedirectToAction("Edit", new { id = data.ProductID });
        }

        // Action hiển thị form để Thêm hoặc Sửa thuộc tính
        public async Task<IActionResult> Attribute(int id, string method, long attributeId = 0)
        {
            switch (method)
            {
                case "add":
                    ViewBag.Title = "Bổ sung thuộc tính cho mặt hàng";
                    var modelAdd = new ProductAttribute() { ProductID = id, AttributeID = 0, DisplayOrder = 1 };
                    return View(modelAdd);

                case "edit":
                    ViewBag.Title = "Cập nhật thuộc tính của mặt hàng";
                    var modelEdit = await CatalogDataService.GetAttributeAsync(attributeId);
                    if (modelEdit == null) return RedirectToAction("Edit", new { id = id });
                    return View(modelEdit);

                case "delete":
                    await CatalogDataService.DeleteAttributeAsync(attributeId);
                    return RedirectToAction("Edit", new { id = id });

                default:
                    return RedirectToAction("Index");
            }
        }

        // Lưu dữ liệu thuộc tính (Add/Update)
        [HttpPost]
        public async Task<IActionResult> SaveAttribute(ProductAttribute data)
        {
            if (string.IsNullOrEmpty(data.AttributeName))
                ModelState.AddModelError(nameof(data.AttributeName), "Tên thuộc tính không được để trống");

            if (!ModelState.IsValid) return View("Attribute", data);

            if (data.AttributeID == 0)
                await CatalogDataService.AddAttributeAsync(data);
            else
                await CatalogDataService.UpdateAttributeAsync(data);

            return RedirectToAction("Edit", new { id = data.ProductID });
        }
    }

}