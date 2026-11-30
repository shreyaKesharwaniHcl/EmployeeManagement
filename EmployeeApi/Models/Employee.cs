using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeeApi.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public String Name { get; set; }=string.Empty;
        public String Department { get; set; }=String.Empty;
        public String Designation { get; set; }=String.Empty;
        public decimal Salary { get; set; }

    }
}