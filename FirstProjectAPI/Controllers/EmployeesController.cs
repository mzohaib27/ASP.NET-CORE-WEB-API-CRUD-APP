using FirstProjectAPI.Data;
using FirstProjectAPI.Models;
using FirstProjectAPI.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FirstProjectAPI.Controllers
    {
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
        {
        private readonly ApplicationDbContext dbContext;

        public EmployeesController(ApplicationDbContext dbContext)
            {
            this.dbContext = dbContext;
            }


        [HttpGet]
        public IActionResult GetAllEmployees()
            {
            var allEmployees = dbContext.Employees.ToList();

            return Ok(allEmployees);
            }

        [HttpGet]
        [Route("{id:guid}")]
        public IActionResult GetEmployeeById(Guid id)
            {
            var emplpoyee = dbContext.Employees.Find(id);
            if(emplpoyee is null)
                {
                return NotFound();
                }
            return Ok(emplpoyee);
            }

        [HttpPost]
        public IActionResult AddEmployee(AddEmployeeDto addEmployeeDto)
            {
            var employeeEntity = new Employee()
                {
                Name = addEmployeeDto.Name,
                Email = addEmployeeDto.Email,
                Phone = addEmployeeDto.Phone,
                Salary = addEmployeeDto.Salary,

                };
            dbContext.Employees.Add(employeeEntity);
            dbContext.SaveChanges();
            return Ok(employeeEntity);
            }

        [HttpPut]
        [Route("{id:guid}")]
        public IActionResult UpdateEmployee(Guid id, UpdateEmployeeDto updateEmployeeDto)
            {
            var employeeDetails = dbContext.Employees.Find(id);
            if(employeeDetails is null)
                {
                return NotFound();
                }
            employeeDetails.Name = updateEmployeeDto.Name;
            employeeDetails.Email = updateEmployeeDto.Email;
            employeeDetails.Phone = updateEmployeeDto.Phone;

            dbContext.SaveChanges();

            return Ok(employeeDetails);

            }

        [HttpDelete]
        [Route("{id:guid}")]
        public IActionResult DeleteEmployee(Guid id)
            {
            var employee = dbContext.Employees.Find(id);
            if(employee is null)
                {
                return NotFound();
                }

            dbContext.Employees.Remove(employee);
            dbContext.SaveChanges();
            return Ok(employee);
            }
        }
    }
