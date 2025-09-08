using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Employee_Management.Data.Model;
using Employee_Management.Entity.Models.RequestDto;
using Employee_Management.Entity.Models.ResponseDto;

namespace Employee_Management.Data.Interfaces
{
    public interface IEmployeeRepo
    {
        Task<Employee> AddEmployee(Employee employee);
        public  Task<List<Employee>> AllEmployee();

        public Task<Employee> GetEmployeeById(int id);
        public Task<Employee> UpdateEmployee(int id, AddEmployeeDto employee);
        public Task<Employee> DeleteEmployee(int id);
        Task<bool> CheckDuplicate(AddEmployeeDto newEmp);
    }
}
