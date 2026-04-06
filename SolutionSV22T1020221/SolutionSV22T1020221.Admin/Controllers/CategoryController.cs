using Microsoft.AspNetCore.Mvc;
using SolutionSV22T1020221.BusinessLayers;
using SolutionSV22T1020221.Models.Common;
using SolutionSV22T1020221.Models.Catalog;

namespace SolutionSV22T1020221.Admin.Controllers
{
    public class CategoryController : Controller
    {
        private const int PAGE_SIZE = 10;

        public async Task<IActionResult> Index(PaginationSearchInput input)
        {
            input.PageSize = PAGE_SIZE;
            if (input.Page <= 0) input.Page = 1;
            input.SearchValue ??= "";

            var model = await CatalogDataService.ListCategoriesAsync(input);
            return View(model);
        }

        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung loại hàng";
            return View("Edit", new Category { CategoryID = 0 });
        }

        public async Task<IActionResult> Edit(int id)
        {
            var model = await CatalogDataService.GetCategoryAsync(id);
            if (model == null) return RedirectToAction("Index");

            ViewBag.Title = "Cập nhật loại hàng";
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(Category data)
        {
            if (string.IsNullOrWhiteSpace(data.CategoryName))
                ModelState.AddModelError(nameof(data.CategoryName), "Tên loại hàng không được để trống");

            if (!ModelState.IsValid)
            {
                ViewBag.Title = data.CategoryID == 0 ? "Bổ sung loại hàng" : "Cập nhật loại hàng";
                return View("Edit", data);
            }

            if (data.CategoryID == 0)
                await CatalogDataService.AddCategoryAsync(data);
            else
                await CatalogDataService.UpdateCategoryAsync(data);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var model = await CatalogDataService.GetCategoryAsync(id);
            if (model == null) return RedirectToAction("Index");

            ViewBag.AllowDelete = !await CatalogDataService.IsUsedCategoryAsync(id);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await CatalogDataService.DeleteCategoryAsync(id);
            return RedirectToAction("Index");
        }
    }
}