using SolutionSV22T1020221.Models.HR;

namespace SolutionSV22T1020221.DataLayers.Interfaces
{
    public interface IEmployeeRepository : IGenericRepository<Employee>
    {
        Task<bool> ValidateEmailAsync(string email, int id = 0);
    }
}