using Microsoft.AspNetCore.Mvc;
using SolutionSV22T1020221.Models.Common;
using SolutionSV22T1020221.Models.Partner;
using SolutionSV22T1020221.BusinessLayer;
using SolutionSV22T1020221.Admin; // Namespace chứa SelectListHelper

namespace SolutionSV22T1020221.Admin.Controllers
{
    public class SupplierController : Controller
    {
        private const int PAGE_SIZE = 10;

        public async Task<IActionResult> Index(int page = 1, string searchValue = "")
        {
            var input = new PaginationSearchInput()
            {
                Page = page,
                PageSize = PAGE_SIZE,
                SearchValue = searchValue ?? ""
            };
            var data = await PartnerDataService.ListSuppliersAsync(input);
            ViewBag.SearchValue = input.SearchValue;
            return View(data);
        }

        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung nhà cung cấp";
            return View("Edit", new Supplier() { SupplierID = 0 });
        }

        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật nhà cung cấp";
            var model = await PartnerDataService.GetSupplierAsync(id);
            if (model == null) return RedirectToAction("Index");
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveData(Supplier data)
        {
            if (string.IsNullOrWhiteSpace(data.SupplierName))
                ModelState.AddModelError(nameof(data.SupplierName), "Tên nhà cung cấp không được để trống");
            if (string.IsNullOrWhiteSpace(data.Email))
                ModelState.AddModelError(nameof(data.Email), "Email không được để trống");
            if (string.IsNullOrWhiteSpace(data.Province))
                ModelState.AddModelError(nameof(data.Province), "Vui lòng chọn Tỉnh/Thành");

            if (!ModelState.IsValid)
            {
                ViewBag.Title = data.SupplierID == 0 ? "Bổ sung nhà cung cấp" : "Cập nhật nhà cung cấp";
                return View("Edit", data);
            }

            if (data.SupplierID == 0) await PartnerDataService.AddSupplierAsync(data);
            else await PartnerDataService.UpdateSupplierAsync(data);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var model = await PartnerDataService.GetSupplierAsync(id);
            if (model == null) return RedirectToAction("Index");

            ViewBag.AllowDelete = !await PartnerDataService.IsUsedSupplierAsync(id);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteData(int id)
        {
            await PartnerDataService.DeleteSupplierAsync(id);
            return RedirectToAction("Index");
        }
    }
}