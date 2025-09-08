using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Employee_Management.Data.Database;
using Employee_Management.Data.Interfaces;
using Employee_Management.Data.Model;
using Employee_Management.Entity.Models.RequestDto;
using Employee_Management.Entity.Models.ResponseDto;
using Microsoft.EntityFrameworkCore;

namespace Employee_Management.Data.Implements
{
    public class EmployeeRepo : IEmployeeRepo
    {
        private readonly ApplicationDbContext _dbcontext;

        public EmployeeRepo(ApplicationDbContext dbcontext ) {
            _dbcontext = dbcontext;
        }

        public async Task<Employee> GetEmployeeById(int id)
        {
            if (await _dbcontext.EmployeeManagement.FindAsync(id) == null)
            {
                return new Employee();
            }
            return await _dbcontext.EmployeeManagement.FindAsync(id);
        }
        public async Task<List<Employee>> AllEmployee()
        {
            return await _dbcontext.EmployeeManagement.ToListAsync();
        }
        public async Task<Employee> AddEmployee(Employee employee)
        {
            await _dbcontext.AddAsync(employee);
            _dbcontext.SaveChanges();
            return employee;
            
        }

        public async Task<bool> CheckDuplicate(AddEmployeeDto newEmp)
        {
            List<Employee> emp = await AllEmployee();
            if (emp != null) {
                IQueryable<Employee> result = emp.AsQueryable().Where(e => e.Name == newEmp.Name && e.EmailId == newEmp.EmailId);
                if (result.Count() > 0) {
                    return true;
                 }
            }
            return false;
        }

        public async Task<Employee> UpdateEmployee(int id, AddEmployeeDto employee)
        {
            var dbEmpDetails = await _dbcontext.EmployeeManagement.FindAsync(id);
            
            if (dbEmpDetails.IsDeleted != true)
            {
                dbEmpDetails.Name = employee.Name;
                dbEmpDetails.EmailId = employee.EmailId;
                dbEmpDetails.MobileNumber = employee.MobileNumber;
                dbEmpDetails.UpdatedAt = DateTime.Now;
            }
            _dbcontext.SaveChanges();
            return await _dbcontext.EmployeeManagement.FindAsync(id);
        }
        public async Task<Employee> DeleteEmployee(int id)
        {
            
            var emp = await _dbcontext.EmployeeManagement.FindAsync(id);
            if (emp != null)
            {
                if (emp.IsDeleted == true) 
                {
                    return null;
                }
                emp.IsActive = false;
                emp.IsDeleted = true;
            }
            _dbcontext.SaveChanges();
            return emp;
        }
    }
}
