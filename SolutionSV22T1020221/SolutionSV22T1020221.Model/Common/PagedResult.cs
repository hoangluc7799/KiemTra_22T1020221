namespace SolutionSV22T1020221.Models.Common
{
    /// <summary>
    /// Lớp dùng để biểu diễn kết quả truy vấn/tìm kiếm dữ liệu dưới dạng phân trang
    /// </summary>
    /// <typeparam name="T">Kiểu của dữ liệu truy vấn được</typeparam>
    public class PagedResult<T> where T : class
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int RowCount { get; set; }

        /// <summary>
        /// Giá trị tìm kiếm dùng để hiển thị lại trên giao diện và duy trì khi chuyển trang
        /// </summary>
        public string SearchValue { get; set; } = "";

        /// <summary>
        /// Danh sách các dòng dữ liệu được hiển thị trên trang hiện tại
        /// </summary>
        public List<T> DataItems { get; set; } = new List<T>();

        public int PageCount
        {
            get
            {
                if (PageSize <= 0) return 1;
                return (int)Math.Ceiling((decimal)RowCount / PageSize);
            }
        }

        public bool HasPreviousPage => Page > 1;
        public bool HasNextPage => Page < PageCount;

        public List<PageItem> GetDisplayPages(int n = 5)
        {
            var result = new List<PageItem>();
            if (PageCount == 0) return result;

            n = n > 0 ? n : 5;
            int currentPage = Page < 1 ? 1 : (Page > PageCount ? PageCount : Page);

            int displayedPages = 2 * n + 1;
            int startPage = currentPage - n;
            int endPage = currentPage + n;

            if (startPage < 1)
            {
                endPage += (1 - startPage);
                startPage = 1;
            }

            if (endPage > PageCount)
            {
                startPage -= (endPage - PageCount);
                endPage = PageCount;
            }

            if (startPage < 1) startPage = 1;
            if (endPage - startPage + 1 > displayedPages) endPage = startPage + displayedPages - 1;

            if (startPage > 1)
            {
                result.Add(new PageItem(1, currentPage == 1));
                if (startPage > 2) result.Add(new PageItem(0));
            }

            for (int i = startPage; i <= endPage; i++)
            {
                result.Add(new PageItem(i, i == currentPage));
            }

            if (endPage < PageCount)
            {
                if (endPage < PageCount - 1) result.Add(new PageItem(0));
                result.Add(new PageItem(PageCount, currentPage == PageCount));
            }

            return result;
        }
    }
}