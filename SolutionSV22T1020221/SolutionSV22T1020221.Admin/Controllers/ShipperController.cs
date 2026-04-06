using Microsoft.AspNetCore.Mvc;
using SolutionSV22T1020221.BusinessLayer;
using SolutionSV22T1020221.Models.Common;
using SolutionSV22T1020221.Models.Partner;

namespace SolutionSV22T1020221.Admin.Controllers
{
    public class ShipperController : Controller
    {
        private const int PAGE_SIZE = 10;

        /// <summary>
        /// Hiển thị danh sách người giao hàng có phân trang và tìm kiếm
        /// </summary>
        public async Task<IActionResult> Index(int page = 1, string searchValue = "")
        {
            var input = new PaginationSearchInput()
            {
                Page = page,
                PageSize = PAGE_SIZE,
                SearchValue = searchValue ?? ""
            };

            var data = await PartnerDataService.ListShippersAsync(input);
            ViewBag.SearchValue = input.SearchValue;
            return View(data);
        }

        /// <summary>
        /// Giao diện thêm mới
        /// </summary>
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung người giao hàng";
            var model = new Shipper() { ShipperID = 0 };
            return View("Edit", model);
        }

        /// <summary>
        /// Giao diện cập nhật
        /// </summary>
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật người giao hàng";
            var model = await PartnerDataService.GetShipperAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            return View(model);
        }

        /// <summary>
        /// Xử lý lưu dữ liệu (Insert/Update)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveData(Shipper data)
        {
            // Kiểm tra tính hợp lệ của dữ liệu
            if (string.IsNullOrWhiteSpace(data.ShipperName))
                ModelState.AddModelError(nameof(data.ShipperName), "Tên người giao hàng không được để trống");

            if (string.IsNullOrWhiteSpace(data.Phone))
                ModelState.AddModelError(nameof(data.Phone), "Số điện thoại không được để trống");

            if (!ModelState.IsValid)
            {
                ViewBag.Title = data.ShipperID == 0 ? "Bổ sung người giao hàng" : "Cập nhật người giao hàng";
                return View("Edit", data);
            }

            // Gọi Business Layer xử lý
            if (data.ShipperID == 0)
                await PartnerDataService.AddShipperAsync(data);
            else
                await PartnerDataService.UpdateShipperAsync(data);

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Giao diện xác nhận xóa (GET) và thực hiện xóa (POST)
        /// </summary>
        public async Task<IActionResult> Delete(int id)
        {
            // Xử lý khi nhấn nút "Xác nhận xóa" (POST)
            if (Request.Method == "POST")
            {
                await PartnerDataService.DeleteShipperAsync(id);
                return RedirectToAction("Index");
            }

            // Xử lý hiển thị trang xác nhận xóa (GET)
            var model = await PartnerDataService.GetShipperAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            ViewBag.Title = "Xóa người giao hàng";
            // Kiểm tra xem Shipper này có đơn hàng nào không để cho phép/chặn xóa
            ViewBag.AllowDelete = !await PartnerDataService.IsUsedShipperAsync(id);

            return View(model);
        }
    }
}