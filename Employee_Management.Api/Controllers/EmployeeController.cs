using Employee_Management.Bussiness.Services.Interfaces;
using Employee_Management.Data.Model;
using Employee_Management.Entity.Models.RequestDto;
using Employee_Management.Entity.Models.ResponseDto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace Employee_Management.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        

        public EmployeeController(IEmployeeService employeeService)

        {
           
            _employeeService = employeeService;
           
        }

        
        [HttpGet]
        public async Task<ActionResult<List<AllEmployeeReqDto>>> GetEmployee()

        {
            Log.Information("Pinging into GetEmployee Get Method.......");
            return Ok(await _employeeService.AllEmployee());
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<ActionResult<AllEmployeeReqDto>> GetEmployeeById(int id)
        {
            Log.Information("Pinging into GetEmployeeById method.......");
            return Ok(await _employeeService.GetEmployeeById(id));
        }

        [HttpPost]
        public async Task<ActionResult<Employee>> AddEmployee([FromBody] AddEmployeeDto employee)

        {
            Log.Information("Pinging into AddEmployee POST method.......");
            if (await _employeeService.AddEmployee(employee) == null)
            {
                return BadRequest("User Already Exit....");
            }
            return Ok(await _employeeService.AddEmployee(employee));
        }


        [HttpPut]
        [Route("{id:int}")]
        public async Task<ActionResult<UpdateDto>> UpdateEmployee(int id, [FromBody] AddEmployeeDto emplopyee)
        {
            Log.Information("Pinging into UpdateEmployee PUT method.......");
            var result = await _employeeService.UpdateEmployee(id, emplopyee);
            if (result == null) return BadRequest("Employee Not Found.....");
            return result;
        }

        [HttpDelete]
        [Route("{id:int}")]
        public async Task<ActionResult<DeleteDto>> DeleteEmployee(int id)
        {
            Log.Information("Pinging into DeleteEmployee DELETE method.......");
            var result = await _employeeService.DeleteEmployee(id);
            if (result == null)
            {
                Log.Error("User Not found ...");
                return BadRequest("User Not Exit......Please enter the correct ID");
            }
            return result;
        }
    }

    
}
