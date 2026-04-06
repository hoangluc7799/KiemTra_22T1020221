using SolutionSV22T1020221.DataLayers.Interfaces;
using SolutionSV22T1020221.DataLayers.SQLServer;
using SolutionSV22T1020221.Models.DataDictionary;
using SolutionSV22T1020221.BusinessLayer;

using System.Threading.Tasks;

namespace SolutionSV22T1020221.BusinessLayers
{
    /// <summary>
    /// Cung cấp các chức năng xử lý dữ liệu liên quan đến từ điển dữ liệu
    /// </summary>
    public static class DictionaryDataService
    {
        private static readonly IDataDictionaryRepository<Province> provinceDB;

        /// <summary>
        /// Ctor
        /// </summary>
        static DictionaryDataService()
        {
            provinceDB = new ProvinceRepository(Configuration.ConnectionString);
        }
        /// <summary>
        /// Lấy danh sách tỉnh thành
        /// </summary>
        /// <returns></returns>
        public static async Task<List<Province>> ListProvincesAsync()
        {
            return await provinceDB.ListAsync();
        }
    }
}