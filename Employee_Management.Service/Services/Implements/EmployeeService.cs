using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Employee_Management.Bussiness.Services.Interfaces;
using Employee_Management.Data.Interfaces;
using Employee_Management.Data.Model;
using Employee_Management.Entity.Models.RequestDto;
using Employee_Management.Entity.Models.ResponseDto;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace Employee_Management.Bussiness.Services.Implements
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepo _employeeRepo;
        private readonly IMapper _mapper;

        public EmployeeService(IEmployeeRepo employeeRepo,IMapper mapper)
        {
            _employeeRepo = employeeRepo;
            _mapper = mapper;
        }

        public async Task<List<AllEmployeeReqDto>> AllEmployee()

        {
            List<Employee> emp = await _employeeRepo.AllEmployee();
            IQueryable<Employee> result = emp.AsQueryable().Where(e=> e.IsDeleted == false && e.IsActive == true);
            
            var res = _mapper.Map<List<AllEmployeeReqDto>>(result);
            Log.Information("The Queryable value's are {@result} ", res);
            return res;
        }

        public async Task<AllEmployeeReqDto> GetEmployeeById(int id)
        {
            var emp = await _employeeRepo.GetEmployeeById(id);
            Log.Information("The By using a GetEmployeeByID method the result is : {@result} ", emp);
            if (emp.IsDeleted == true)
            {
                return new AllEmployeeReqDto();
            }
            return _mapper.Map<AllEmployeeReqDto>(emp);

        }

        public async Task<Employee> AddEmployee(AddEmployeeDto employee)
        {
            bool result = await _employeeRepo.CheckDuplicate(employee);
            if (result)
            {
                Log.Error("User Exit.....");
                Log.Error("User Already Exit........");
                return null;
            }
            var user = _mapper.Map<Employee>(employee);
            user.IsFirstLogin = true;
            user.IsActive = true;
            user.IsDeleted = false;
            user.CreatedAt = DateTime.Now;
            user.UpdatedAt = DateTime.Now;
            Log.Information("The New Added Employee Details are {@user} : ",user);

            return await _employeeRepo.AddEmployee(user);
        }

        public async Task<UpdateDto> UpdateEmployee(int id, AddEmployeeDto employee)
        {
            
            var emp = await _employeeRepo.UpdateEmployee(id, employee);
            //if (emp.IsDeleted != true)
            //{
            //    emp = _mapper.Map<Employee>(employee);
            //}
            if (emp.IsDeleted == true)
            {
                Log.Error("User Not found...");
                return null;
            }
            Log.Information("The Updated Employee details are {@emp}", emp);
            return _mapper.Map<UpdateDto>(emp);
        }

        public async Task<DeleteDto> DeleteEmployee(int id)
        {
            var emp = await _employeeRepo.DeleteEmployee(id);

            return _mapper.Map<DeleteDto>(emp);
        }
    }
}
