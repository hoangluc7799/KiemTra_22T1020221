using Dapper;
using SolutionSV22T1020221.DataLayer.Interface;
using SolutionSV22T1020221.Model.Catalog;
using System.Data;
using System.Collections.Generic;
using System.Linq;

namespace SolutionSV22T1020221.DataLayer.SQL
{
    public class ProductRepository : BaseRepository, IProductRepository
    {
        public ProductRepository(string connectionString) : base(connectionString) { }

        public IList<Product> List(int page = 1, int pageSize = 0, string searchValue = "", int categoryID = 0, decimal minPrice = 0, decimal maxPrice = 0)
        {
            using (var cn = GetConnection())
            {
                // Truy vấn khớp với tên cột trong ảnh 1: ProductID, ProductName, ProductDescription, SupplierID, CategoryID, Unit, Price, Photo, IsSelling
                string sql = @"SELECT * FROM Products 
                               WHERE (@searchValue = '' OR ProductName LIKE @searchValue)
                                 AND (@categoryID = 0 OR CategoryID = @categoryID)
                                 AND (Price >= @minPrice)
                                 AND (@maxPrice = 0 OR Price <= @maxPrice)
                               ORDER BY ProductID
                               OFFSET (@page - 1) * @pageSize ROWS 
                               FETCH NEXT @pageSize ROWS ONLY";

                var parameters = new
                {
                    page,
                    pageSize,
                    searchValue = $"%{searchValue}%",
                    categoryID,
                    minPrice,
                    maxPrice
                };
                return cn.Query<Product>(sql, parameters).ToList();
            }
        }

        public int Count(string searchValue = "", int categoryID = 0, decimal minPrice = 0, decimal maxPrice = 0)
        {
            using (var cn = GetConnection())
            {
                string sql = @"SELECT COUNT(*) FROM Products 
                               WHERE (@searchValue = '' OR ProductName LIKE @searchValue)
                                 AND (@categoryID = 0 OR CategoryID = @categoryID)
                                 AND (Price >= @minPrice)
                                 AND (@maxPrice = 0 OR Price <= @maxPrice)";

                var parameters = new
                {
                    searchValue = $"%{searchValue}%",
                    categoryID,
                    minPrice,
                    maxPrice
                };
                return cn.ExecuteScalar<int>(sql, parameters);
            }
        }

        public Product? Get(int productID)
        {
            using (var cn = GetConnection())
            {
                string sql = @"SELECT * FROM Products WHERE ProductID = @productID";
                return cn.QueryFirstOrDefault<Product>(sql, new { productID });
            }
        }

        public IList<Category> ListCategories()
        {
            using (var cn = GetConnection())
            {
                // Khớp với ảnh 2: CategoryID, CategoryName, Description
                string sql = @"SELECT * FROM Categories ORDER BY CategoryName";
                return cn.Query<Category>(sql).ToList();
            }
        }
    }
}