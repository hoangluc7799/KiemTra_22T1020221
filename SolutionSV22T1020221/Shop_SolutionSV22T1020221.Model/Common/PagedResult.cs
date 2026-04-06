using System.Collections.Generic;

namespace SolutionSV22T1020221.Model.Common
{
    public class PagedResult<T> where T : class
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int RowCount { get; set; }
        public int PageCount => (int)System.Math.Ceiling((double)RowCount / PageSize);
        public List<T> Data { get; set; } = new List<T>();
    }
}