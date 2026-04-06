using SolutionSV22T1020221.BusinessLayer;
using SolutionSV22T1020221.DataLayers.Interfaces;
using SolutionSV22T1020221.DataLayers.SQLServer;
using SolutionSV22T1020221.Models.Catalog;
using SolutionSV22T1020221.Models.Common;

namespace SolutionSV22T1020221.BusinessLayers
{
    public static class CatalogDataService
    {
        private static readonly IProductRepository productDB;
        private static readonly ICategoryRepository categoryDB;

        static CatalogDataService()
        {
            // Đảm bảo Configuration.ConnectionString đã được cấu hình trong Web App
            string connectionString = Configuration.ConnectionString;
            productDB = new ProductRepository(connectionString);
            categoryDB = new CategoryRepository(connectionString);
        }

        #region Category (Loại hàng)

        public static async Task<PagedResult<Category>> ListCategoriesAsync(PaginationSearchInput input)
        {
            var result = await categoryDB.ListAsync(input);
            if (result != null) result.SearchValue = input.SearchValue ?? "";
            return result;
        }

        public static async Task<Category?> GetCategoryAsync(int categoryID) => await categoryDB.GetAsync(categoryID);
        public static async Task<int> AddCategoryAsync(Category data) => await categoryDB.AddAsync(data);
        public static async Task<bool> UpdateCategoryAsync(Category data) => await categoryDB.UpdateAsync(data);
        public static async Task<bool> DeleteCategoryAsync(int categoryID)
        {
            if (await categoryDB.IsUsedAsync(categoryID)) return false;
            return await categoryDB.DeleteAsync(categoryID);
        }
        public static async Task<bool> IsUsedCategoryAsync(int categoryID) => await categoryDB.IsUsedAsync(categoryID);

        #endregion

        #region Product (Mặt hàng)

        public static async Task<PagedResult<Product>> ListProductsAsync(ProductSearchInput input)
        {
            var result = await productDB.ListAsync(input);
            if (result != null) result.SearchValue = input.SearchValue ?? "";
            return result;
        }

        public static async Task<Product?> GetProductAsync(int productID) => await productDB.GetAsync(productID);
        public static async Task<int> AddProductAsync(Product data) => await productDB.AddAsync(data);
        public static async Task<bool> UpdateProductAsync(Product data) => await productDB.UpdateAsync(data);
        public static async Task<bool> DeleteProductAsync(int productID)
        {
            if (await productDB.IsUsedAsync(productID)) return false;
            return await productDB.DeleteAsync(productID);
        }
        public static async Task<bool> IsUsedProductAsync(int productID) => await productDB.IsUsedAsync(productID);

        #endregion

        #region ProductAttribute (Thuộc tính mặt hàng)

        public static async Task<List<ProductAttribute>> ListAttributesAsync(int productID) => await productDB.ListAttributesAsync(productID);
        public static async Task<ProductAttribute?> GetAttributeAsync(long attributeID) => await productDB.GetAttributeAsync(attributeID);
        public static async Task<long> AddAttributeAsync(ProductAttribute data) => await productDB.AddAttributeAsync(data);
        public static async Task<bool> UpdateAttributeAsync(ProductAttribute data) => await productDB.UpdateAttributeAsync(data);
        public static async Task<bool> DeleteAttributeAsync(long attributeID) => await productDB.DeleteAttributeAsync(attributeID);

        #endregion

        #region ProductPhoto (Ảnh mặt hàng)

        public static async Task<List<ProductPhoto>> ListPhotosAsync(int productID) => await productDB.ListPhotosAsync(productID);
        public static async Task<ProductPhoto?> GetPhotoAsync(long photoID) => await productDB.GetPhotoAsync(photoID);
        public static async Task<long> AddPhotoAsync(ProductPhoto data) => await productDB.AddPhotoAsync(data);
        public static async Task<bool> UpdatePhotoAsync(ProductPhoto data) => await productDB.UpdatePhotoAsync(data);
        public static async Task<bool> DeletePhotoAsync(long photoID) => await productDB.DeletePhotoAsync(photoID);

        #endregion
    }
}