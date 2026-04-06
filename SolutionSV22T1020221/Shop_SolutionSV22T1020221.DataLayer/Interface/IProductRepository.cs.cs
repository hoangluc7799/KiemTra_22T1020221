using SolutionSV22T1020221.Model.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolutionSV22T1020221.DataLayer.Interface
{
    public interface IProductRepository
    {
        /// <summary>
        /// Tìm kiếm và phân trang sản phẩm
        /// </summary>
        IList<Product> List(int page = 1, int pageSize = 0,
                           string searchValue = "", int categoryID = 0,
                           decimal minPrice = 0, decimal maxPrice = 0);

        /// <summary>
        /// Đếm tổng số lượng sản phẩm thỏa điều kiện lọc (để phân trang)
        /// </summary>
        int Count(string searchValue = "", int categoryID = 0,
                  decimal minPrice = 0, decimal maxPrice = 0);

        /// <summary>
        /// Lấy thông tin chi tiết của 1 sản phẩm
        /// </summary>
        Product? Get(int productID);

        /// <summary>
        /// Lấy toàn bộ danh mục loại hàng (đổ vào SelectBox lọc)
        /// </summary>
        IList<Category> ListCategories();
    }
}
