using Microsoft.AspNetCore.Mvc;
using SolutionSV22T1020221.Models.Partner;
using SolutionSV22T1020221.Models.Common;
using SolutionSV22T1020221.BusinessLayer;
using SolutionSV22T1020221.Admin;
using Microsoft.AspNetCore.Authorization;

namespace SolutionSV22T1020221.Admin.Controllers
{
//[Authorize]// Để trước thì có tác dụng với tất cả các action
    public class CustomerController : Controller
    {
    
    public const string SEARCH_CUSTOMER = "search_customer";
        private const int PAGE_SIZE = 10;

        public async Task<IActionResult> Index(int page = 1, string searchValue = "")
        {
            var input = new PaginationSearchInput()
            {
                Page = page,
                PageSize = PAGE_SIZE,
                SearchValue = searchValue ?? ""
            };
            var result = await PartnerDataService.ListCustomersAsync(input);
            ViewBag.SearchValue = searchValue;
            return View(result);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Title = "Bổ sung khách hàng";
            var model = new Customer() { CustomerID = 0, IsLocked = false };
            return View("Edit", model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật thông tin khách hàng";
            var model = await PartnerDataService.GetCustomerAsync(id);
            if (model == null) return RedirectToAction("Index");

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveData(Customer data)
        {
            try
            {
                ViewBag.Title = data.CustomerID == 0 ? "Bổ sung khách hàng" : "Cập nhật thông tin khách hàng";

                // 1. Kiểm tra dữ liệu (Validation)
                if (string.IsNullOrWhiteSpace(data.CustomerName))
                    ModelState.AddModelError(nameof(data.CustomerName), "Vui lòng nhập tên khách hàng");

                if (string.IsNullOrWhiteSpace(data.Email))
                    ModelState.AddModelError(nameof(data.Email), "Vui lòng nhập email khách hàng");
                else if (!await PartnerDataService.ValidatelCustomerEmailAsync(data.Email, data.CustomerID))
                    ModelState.AddModelError(nameof(data.Email), "Email này đã được sử dụng bởi khách hàng khác");

                if (!ModelState.IsValid)
                    return View("Edit", data);

                // 2. Tiền xử lý (Tránh null xuống DB)
                data.ContactName ??= "";
                data.Address ??= "";
                data.Phone ??= "";
                data.Province ??= "";

                // 3. Lưu vào DB
                if (data.CustomerID == 0)
                    await PartnerDataService.AddCustomerAsync(data);
                else
                    await PartnerDataService.UpdateCustomerAsync(data);

                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Hệ thống đang bận. Vui lòng thử lại sau.");
                return View("Edit", data);
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            var model = await PartnerDataService.GetCustomerAsync(id);
            if (model == null) return RedirectToAction("Index");

            if (Request.Method == "POST")
            {
                if (await PartnerDataService.IsUsedCustomerAsync(id))
                {
                    ViewBag.Error = "Không thể xóa khách hàng này vì đã có dữ liệu liên quan (đơn hàng).";
                    return View(model);
                }
                await PartnerDataService.DeleteCustomerAsync(id);
                return RedirectToAction("Index");
            }
            return View(model);
        }



    }
}