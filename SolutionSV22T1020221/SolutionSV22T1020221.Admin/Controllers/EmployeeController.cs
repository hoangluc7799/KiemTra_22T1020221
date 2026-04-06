using Microsoft.AspNetCore.Mvc;
using SolutionSV22T1020221.BusinessLayers;
using SolutionSV22T1020221.Models.Common;
using SolutionSV22T1020221.Models.HR;

namespace SolutionSV22T1020221.Admin.Controllers
{
    public class EmployeeController : Controller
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
            var result = await HRDataService.ListEmployeesAsync(input);
            ViewBag.SearchValue = input.SearchValue;
            return View(result);
        }

        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung nhân viên";
            var model = new Employee() { EmployeeID = 0, BirthDate = new DateTime(1990, 1, 1), IsWorking = true };
            return View("Edit", model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật nhân viên";
            var model = await HRDataService.GetEmployeeAsync(id);
            if (model == null) return RedirectToAction("Index");
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveData(Employee data, string birthDateInput, IFormFile? uploadPhoto)
        {
            // Kiểm tra sơ bộ
            if (string.IsNullOrWhiteSpace(data.FullName))
                ModelState.AddModelError(nameof(data.FullName), "Họ tên không được để trống");

            if (!ModelState.IsValid)
            {
                ViewBag.Title = data.EmployeeID == 0 ? "Bổ sung nhân viên" : "Cập nhật nhân viên";
                return View("Edit", data);
            }

            // Xử lý lưu ảnh (nếu có) và gọi Service
            if (data.EmployeeID == 0) await HRDataService.AddEmployeeAsync(data);
            else await HRDataService.UpdateEmployeeAsync(data);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var model = await HRDataService.GetEmployeeAsync(id);
            if (model == null) return RedirectToAction("Index");
            ViewBag.AllowDelete = !await HRDataService.IsUsedEmployeeAsync(id);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteData(int id)
        {
            await HRDataService.DeleteEmployeeAsync(id);
            return RedirectToAction("Index");
        }
    }
}