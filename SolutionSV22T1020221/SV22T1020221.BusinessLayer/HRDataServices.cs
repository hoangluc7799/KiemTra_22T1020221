using SolutionSV22T1020221.BusinessLayer;
using SolutionSV22T1020221.DataLayers.Interfaces;
using SolutionSV22T1020221.DataLayers.SQLServer;
using SolutionSV22T1020221.Models.Common;
using SolutionSV22T1020221.Models.HR;

namespace SolutionSV22T1020221.BusinessLayers
{
    public static class HRDataService
    {
        private static readonly IEmployeeRepository employeeDB;

        static HRDataService()
        {
            employeeDB = new EmployeeRepository(Configuration.ConnectionString);
        }

        public static async Task<bool> IsUsedEmployeeAsync(int id)
        {
            return await employeeDB.IsUsed(id);
        }

        public static async Task<PagedResult<Employee>> ListEmployeesAsync(PaginationSearchInput input)
        {
            return await employeeDB.ListAsync(input);
        }

        public static async Task<Employee?> GetEmployeeAsync(int id)
        {
            return await employeeDB.GetAsync(id);
        }

        public static async Task<int> AddEmployeeAsync(Employee data)
        {
            return await employeeDB.AddAsync(data);
        }

        public static async Task<bool> UpdateEmployeeAsync(Employee data)
        {
            return await employeeDB.UpdateAsync(data);
        }

        public static async Task<bool> DeleteEmployeeAsync(int id)
        {
            if (await employeeDB.IsUsed(id))
                return false;

            return await employeeDB.DeleteAsync(id);
        }

        public static async Task<bool> ValidateEmployeeEmailAsync(string email, int id = 0)
        {
            return await employeeDB.ValidateEmailAsync(email, id);
        }
    }
}