
using System;
using System.Collections.Generic;
using System.Linq;
using EmployeeApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private static readonly List<Employee> employees = new()
        {
            new Employee
            {
                Id = 1,
                Name = "Shreya",
                Department = "IT",
                Designation = "Student",
                Salary = 1000000
            },
            new Employee
            {
                Id = 2,
                Name = "Ritick",
                Department = "IT",
                Designation = "Student",
                Salary = 2000000
            },
            new Employee
            {
                Id = 3,
                Name = "Riya",
                Department = "CS",
                Designation = "Student",
                Salary = 1000000
            }
        };

        // Get All Employees
        [HttpGet]
        public ActionResult<List<Employee>> GetEmployee()
        {
            return Ok(employees);
        }

        // Get Employee By Id
        [HttpGet("{id}")]
        public ActionResult<Employee> GetEmployeeById(int id)
        {
            var employee = employees.FirstOrDefault(t => t.Id == id);

            if (employee == null)
            {
                return NotFound("Employee not Found");
            }

            return Ok(employee);
        }
    }
}
