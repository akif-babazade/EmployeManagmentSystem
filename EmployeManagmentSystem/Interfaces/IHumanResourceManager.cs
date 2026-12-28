using EmployeManagmentSystem.Enums;
using EmployeManagmentSystem.Models;

namespace EmployeManagmentSystem.Interfaces
{
    public interface IHumanResourceManager
    {
        List<Department> Departments { get; set; }

        void AddDepartment(string name, int workerLimit, decimal salaryLimit);
        List<Department> GetDepartments();
        void EditDepartment(string oldName, string newName);
        Employee AddEmployee(string fullName, string position, decimal salary, string departmentName);
        void RemoveEmployee(string employeeNo, string departmentName);
        void EditEmployee(string employeeNo, decimal newSalary, string newPosition);
        List<Employee> Search(string text);

        // Bonus
        void ChangeEmployeeStatus(string employeeNo, EmployeeStatus status);
        void ChangeDepartmentStatus(string departmentName, DepartmentStatus status);
        List<Employee> GetEmployeesByStatus(EmployeeStatus status);
        List<Department> GetDepartmentsByStatus(DepartmentStatus status);
        void RemoveDepartment(string departmentName);
    }
}
