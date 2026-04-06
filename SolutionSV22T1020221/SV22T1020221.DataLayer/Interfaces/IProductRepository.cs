using SolutionSV22T1020221.Models.Catalog;
using SolutionSV22T1020221.Models.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SolutionSV22T1020221.DataLayers.Interfaces
{
    public interface IProductRepository
    {
        Task<PagedResult<Product>> ListAsync(ProductSearchInput input);
        Task<Product?> GetAsync(int productID);
        Task<int> AddAsync(Product data);
        Task<bool> UpdateAsync(Product data);
        Task<bool> DeleteAsync(int productID);
        Task<bool> IsUsedAsync(int productID);

        // Attributes
        Task<List<ProductAttribute>> ListAttributesAsync(int productID);
        Task<ProductAttribute?> GetAttributeAsync(long attributeID);
        Task<long> AddAttributeAsync(ProductAttribute data);
        Task<bool> UpdateAttributeAsync(ProductAttribute data);
        Task<bool> DeleteAttributeAsync(long attributeID);

        // Photos (Đã sửa tên hàm có chữ 's' ở đây)
        Task<List<ProductPhoto>> ListPhotosAsync(int productID);
        Task<ProductPhoto?> GetPhotoAsync(long photoID);
        Task<long> AddPhotoAsync(ProductPhoto data);
        Task<bool> UpdatePhotoAsync(ProductPhoto data);
        Task<bool> DeletePhotoAsync(long photoID);
    }
}