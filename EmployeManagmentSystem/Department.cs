using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeManagmentSystem
{
    public class Department
    {
        public string Name { get; set; }
        public int WorkerLimit { get; set; }
        public decimal SalaryLimit { get; set; }
        public Employees[] Employees { get; set; }
        public DepartmentStatus Status { get; set; }

        public Department(string name, int workerLimit, decimal salaryLimit)
        {
            Name = name;
            WorkerLimit = workerLimit;
            SalaryLimit = salaryLimit;
            Status = DepartmentStatus.Active;
        }

        public Department()
        {
            WorkerLimit = 3;
            SalaryLimit = 100000;
            Status = DepartmentStatus.Inactive;
        }

       

        public decimal CalcSalaryAverage()
        {
            decimal totalSalary = 0;
            int employeeCount = 0;

            if (Employees != null && Employees.Length > 0)
            {
                for (int i = 0; i < Employees.Length; i++)
                {
                    if (Employees[i] != null)
                    {
                        totalSalary += Employees[i].Salary;
                        employeeCount++;
                    }
                    if (employeeCount > 0)
                    {
                        return totalSalary / employeeCount;
                    }
                }
            }
            return 0;
        }
       
    }
    public interface IHumanREsourceManager
    {
        List<Department> Departments { get; set; }
        public string AddDepartment();
        public void GetDepartments();
        public string EditDepartment();
        public string AddEmployee();
        public string RemoveEmployee();
        public void EditEmployee();
        public List<Employees> GetEmployees(string search);
    }
}
