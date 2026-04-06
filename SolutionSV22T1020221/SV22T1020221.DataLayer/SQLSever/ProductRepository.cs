using Dapper;
using Microsoft.Data.SqlClient;
using SolutionSV22T1020221.DataLayer.SQLServer;
using SolutionSV22T1020221.DataLayers.Interfaces;
using SolutionSV22T1020221.Models.Catalog;
using SolutionSV22T1020221.Models.Common;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SolutionSV22T1020221.DataLayers.SQLServer
{
    public class ProductRepository : BaseRepository, IProductRepository
    {
        public ProductRepository(string connectionString) : base(connectionString) { }

        public async Task<PagedResult<Product>> ListAsync(ProductSearchInput input)
        {
            using (var cn = new SqlConnection(_connectionString))
            {
                var sql = @"SELECT * FROM Products 
                    WHERE (@SearchValue = '' OR ProductName LIKE @SearchValue)
                      AND (@CategoryID = 0 OR CategoryID = @CategoryID)
                      AND (@SupplierID = 0 OR SupplierID = @SupplierID)
                      AND (Price >= @MinPrice)
                      AND (@MaxPrice = 0 OR Price <= @MaxPrice)
                    ORDER BY ProductName 
                    OFFSET (@Page - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY;

                    SELECT COUNT(*) FROM Products 
                    WHERE (@SearchValue = '' OR ProductName LIKE @SearchValue)
                      AND (@CategoryID = 0 OR CategoryID = @CategoryID)
                      AND (@SupplierID = 0 OR SupplierID = @SupplierID)
                      AND (Price >= @MinPrice)
                      AND (@MaxPrice = 0 OR Price <= @MaxPrice);";

                var parameters = new
                {
                    SearchValue = $"%{input.SearchValue}%",
                    CategoryID = input.CategoryID,
                    SupplierID = input.SupplierID,
                    MinPrice = input.MinPrice,
                    MaxPrice = input.MaxPrice,
                    Page = input.Page,
                    PageSize = input.PageSize
                };

                using (var multi = await cn.QueryMultipleAsync(sql, parameters))
                {
                    return new PagedResult<Product>
                    {
                        DataItems = (await multi.ReadAsync<Product>()).ToList(),
                        RowCount = await multi.ReadFirstAsync<int>(),
                        PageSize = input.PageSize,
                        Page = input.Page,
                        SearchValue = input.SearchValue
                    };
                }
            }
        }
        public async Task<Product?> GetAsync(int productID)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.QueryFirstOrDefaultAsync<Product>("SELECT * FROM Products WHERE ProductID = @productID", new { productID });
        }

        public async Task<int> AddAsync(Product data)
        {
            using var conn = new SqlConnection(_connectionString);
            var sql = @"INSERT INTO Products(ProductName, ProductDescription, SupplierID, CategoryID, Unit, Price, Photo, IsSelling)
                        VALUES(@ProductName, @ProductDescription, @SupplierID, @CategoryID, @Unit, @Price, @Photo, @IsSelling);
                        SELECT CAST(SCOPE_IDENTITY() as int)";
            return await conn.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> UpdateAsync(Product data)
        {
            using var conn = new SqlConnection(_connectionString);
            var sql = @"UPDATE Products SET ProductName=@ProductName, ProductDescription=@ProductDescription, SupplierID=@SupplierID, 
                        CategoryID=@CategoryID, Unit=@Unit, Price=@Price, Photo=@Photo, IsSelling=@IsSelling WHERE ProductID=@ProductID";
            return await conn.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> DeleteAsync(int productID)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.ExecuteAsync("DELETE FROM Products WHERE ProductID=@ProductID", new { productID }) > 0;
        }

        public async Task<bool> IsUsedAsync(int productID)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.ExecuteScalarAsync<bool>("SELECT CASE WHEN EXISTS(SELECT 1 FROM OrderDetails WHERE ProductID=@ProductID) THEN 1 ELSE 0 END", new { productID });
        }

        // --- PHOTOS ---
        public async Task<List<ProductPhoto>> ListPhotosAsync(int productID)
        {
            using var conn = new SqlConnection(_connectionString);
            return (await conn.QueryAsync<ProductPhoto>("SELECT * FROM ProductPhotos WHERE ProductID=@ProductID ORDER BY DisplayOrder", new { productID })).ToList();
        }

        public async Task<ProductPhoto?> GetPhotoAsync(long photoID)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.QueryFirstOrDefaultAsync<ProductPhoto>("SELECT * FROM ProductPhotos WHERE PhotoID=@PhotoID", new { photoID });
        }

        public async Task<long> AddPhotoAsync(ProductPhoto data)
        {
            using var conn = new SqlConnection(_connectionString);
            var sql = @"INSERT INTO ProductPhotos(ProductID, Photo, Description, DisplayOrder, IsHidden)
                        VALUES(@ProductID, @Photo, @Description, @DisplayOrder, @IsHidden);
                        SELECT CAST(SCOPE_IDENTITY() as bigint)";
            return await conn.ExecuteScalarAsync<long>(sql, data);
        }

        public async Task<bool> UpdatePhotoAsync(ProductPhoto data)
        {
            using var conn = new SqlConnection(_connectionString);
            var sql = @"UPDATE ProductPhotos SET Photo=@Photo, Description=@Description, DisplayOrder=@DisplayOrder, IsHidden=@IsHidden WHERE PhotoID=@PhotoID";
            return await conn.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> DeletePhotoAsync(long photoID)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.ExecuteAsync("DELETE FROM ProductPhotos WHERE PhotoID=@PhotoID", new { photoID }) > 0;
        }

        // --- ATTRIBUTES ---
        public async Task<List<ProductAttribute>> ListAttributesAsync(int productID)
        {
            using var conn = new SqlConnection(_connectionString);
            return (await conn.QueryAsync<ProductAttribute>("SELECT * FROM ProductAttributes WHERE ProductID=@ProductID ORDER BY DisplayOrder", new { productID })).ToList();
        }

        public async Task<ProductAttribute?> GetAttributeAsync(long attributeID)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.QueryFirstOrDefaultAsync<ProductAttribute>("SELECT * FROM ProductAttributes WHERE AttributeID=@AttributeID", new { attributeID });
        }

        public async Task<long> AddAttributeAsync(ProductAttribute data)
        {
            using var conn = new SqlConnection(_connectionString);
            var sql = @"INSERT INTO ProductAttributes(ProductID, AttributeName, AttributeValue, DisplayOrder)
                        VALUES(@ProductID, @AttributeName, @AttributeValue, @DisplayOrder);
                        SELECT CAST(SCOPE_IDENTITY() as bigint)";
            return await conn.ExecuteScalarAsync<long>(sql, data);
        }

        public async Task<bool> UpdateAttributeAsync(ProductAttribute data)
        {
            using var conn = new SqlConnection(_connectionString);
            var sql = @"UPDATE ProductAttributes SET AttributeName=@AttributeName, AttributeValue=@AttributeValue, DisplayOrder=@DisplayOrder WHERE AttributeID=@AttributeID";
            return await conn.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> DeleteAttributeAsync(long attributeID)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.ExecuteAsync("DELETE FROM ProductAttributes WHERE AttributeID=@AttributeID", new { attributeID }) > 0;
        }
    }
}