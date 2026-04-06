using SolutionSV22T1020221.Models.Common;

namespace SolutionSV22T1020221.Admin.Models
{   ///Biểu diễn kết quả đầu ra khi tìm kiếm và hiển thị dữ liệu dưới dạng phân trang
    public class PaginationSearchViewModel<T> where T : class
    {
        public required PaginationSearchInput Input { get; set; }

        public required PagedResult<T> Result { get; set; }
    }
}
