using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeManagmentSystem
{
    public class Employees
    {
        public string FullName { get; set; }
        public string Position { get; set; }
        public decimal Salary { get; set; }
        public string DepartmentName { get; set; }
        public EmployeeStatus Status { get; set; }
        public int No { get; set; }
    };
}
