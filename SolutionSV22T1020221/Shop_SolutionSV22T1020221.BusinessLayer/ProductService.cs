using SolutionSV22T1020221.DataLayer.Interface;
using SolutionSV22T1020221.DataLayer.SQL;
using SolutionSV22T1020221.Model.Catalog;

namespace SolutionSV22T1020221.BusinessLayer
{
    public static class ProductService
    {
        private static IProductRepository _productDB;

        public static void Initialize(string connectionString)
        {
            _productDB = new ProductRepository(connectionString);
        }

        // Trả về danh sách sản phẩm dựa trên Input search
        public static List<Product> ListProducts(ProductSearchInput input, out int rowCount)
        {
            rowCount = _productDB.Count(input.SearchValue, input.CategoryID, input.MinPrice, input.MaxPrice);
            return _productDB.List(input.Page, input.PageSize, input.SearchValue, input.CategoryID, input.MinPrice, input.MaxPrice).ToList();
        }

        public static Product? GetProduct(int productID)
        {
            return _productDB.Get(productID);
        }

        public static List<Category> ListCategories()
        {
            return _productDB.ListCategories().ToList();
        }
    }
}