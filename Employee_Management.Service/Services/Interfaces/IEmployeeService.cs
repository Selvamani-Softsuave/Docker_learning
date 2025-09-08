
using Employee_Management.Data.Model;
using Employee_Management.Entity.Models.RequestDto;
using Employee_Management.Entity.Models.ResponseDto;

namespace Employee_Management.Bussiness.Services.Interfaces
{
    public interface IEmployeeService
    {
        public Task<List<AllEmployeeReqDto>> AllEmployee();
        public Task<Employee> AddEmployee(AddEmployeeDto employee);
        Task<AllEmployeeReqDto> GetEmployeeById(int id);
        Task<UpdateDto> UpdateEmployee(int id, AddEmployeeDto emplopyee);
        Task<DeleteDto> DeleteEmployee(int id);
    }
    
}
