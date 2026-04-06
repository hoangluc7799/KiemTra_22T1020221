using SolutionSV22T1020221.Models.Catalog;
using SolutionSV22T1020221.Models.Common;

namespace SolutionSV22T1020221.DataLayers.Interfaces
{
    public interface ICategoryRepository
    {
        Task<PagedResult<Category>> ListAsync(PaginationSearchInput input);
        Task<Category?> GetAsync(int categoryID);
        Task<int> AddAsync(Category data);
        Task<bool> UpdateAsync(Category data);
        Task<bool> DeleteAsync(int categoryID);
        Task<bool> IsUsedAsync(int categoryID);
    }
}