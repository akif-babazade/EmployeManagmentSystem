using EmployeManagmentSystem.Enums;
using EmployeManagmentSystem.Exceptions;
using EmployeManagmentSystem.Interfaces;
using EmployeManagmentSystem.Models;

namespace EmployeManagmentSystem.Services
{
    public class HumanResourceManager : IHumanResourceManager
    {
        // Nömrələr 1000-dən başlayır: sistemə əlavə olunan 35-ci işçi -> 1035
        private int _employeeCounter = 1000;

        public List<Department> Departments { get; set; } = new List<Department>();

        public void AddDepartment(string name, int workerLimit, decimal salaryLimit)
        {
            Department department = new Department(name, workerLimit, salaryLimit);

            if (FindDepartment(department.Name) != null)
                throw new DuplicateDepartmentException($"'{department.Name}' adlı departament artıq mövcuddur.");

            Departments.Add(department);
        }

        public List<Department> GetDepartments()
        {
            return new List<Department>(Departments);
        }

        public void EditDepartment(string oldName, string newName)
        {
            Department department = GetDepartment(oldName);

            if (string.IsNullOrWhiteSpace(newName) || newName.Trim().Length < Department.MinNameLength)
                throw new InvalidDepartmentDataException($"Departament adı minimum {Department.MinNameLength} simvoldan ibarət olmalıdır.");

            Department existing = FindDepartment(newName);
            if (existing != null && existing != department)
                throw new DuplicateDepartmentException($"'{newName.Trim()}' adlı departament artıq mövcuddur.");

            department.Name = newName;
            foreach (Employee employee in department.Employees)
                employee.DepartmentName = department.Name;
        }

        public Employee AddEmployee(string fullName, string position, decimal salary, string departmentName)
        {
            Department department = GetDepartment(departmentName);

            if (department.Status == DepartmentStatus.Inactive)
                throw new InvalidDepartmentDataException($"'{department.Name}' departamenti Inactive statusundadır, işçi əlavə etmək olmaz.");

            Employee employee = new Employee(fullName, position, salary, department.Name);

            if (department.ActiveEmployeeCount() + 1 > department.WorkerLimit)
                throw new EmployeeLimitExceededException($"'{department.Name}' departamentində işçi limiti ({department.WorkerLimit}) dolub.");

            if (department.CalcTotalSalary() + employee.Salary > department.SalaryLimit)
                throw new SalaryLimitExceededException($"'{department.Name}' departamentinin maaş limiti ({department.SalaryLimit}) aşılır.");

            // Nömrə bütün yoxlamalardan sonra yaradılır ki, uğursuz cəhd sayğacı artırmasın
            string no = GenerateEmployeeNo(department.Name);
            if (FindEmployee(no) != null)
                throw new DuplicateEmployeeException($"'{no}' nömrəli işçi artıq mövcuddur.");

            employee.No = no;
            _employeeCounter++;
            department.AddEmployee(employee);
            return employee;
        }

        public void RemoveEmployee(string employeeNo, string departmentName)
        {
            Department department = GetDepartment(departmentName);

            foreach (Employee employee in department.Employees)
            {
                if (SameText(employee.No, employeeNo))
                {
                    department.RemoveEmployee(employee);
                    return;
                }
            }

            throw new EmployeeNotFoundException($"'{departmentName}' departamentində '{employeeNo}' nömrəli işçi tapılmadı.");
        }

        public void EditEmployee(string employeeNo, decimal newSalary, string newPosition)
        {
            Employee employee = GetEmployee(employeeNo);
            Department department = GetDepartment(employee.DepartmentName);

            // Yeni məlumatların düzgünlüyünü yoxlamaq üçün müvəqqəti işçi
            Employee check = new Employee(employee.FullName, newPosition, newSalary, employee.DepartmentName);

            if (employee.IsActive())
            {
                decimal newTotal = department.CalcTotalSalary() - employee.Salary + check.Salary;
                if (newTotal > department.SalaryLimit)
                    throw new SalaryLimitExceededException($"'{department.Name}' departamentinin maaş limiti ({department.SalaryLimit}) aşılır.");
            }

            employee.Position = check.Position;
            employee.Salary = check.Salary;
        }

        public List<Employee> Search(string text)
        {
            List<Employee> result = new List<Employee>();

            if (string.IsNullOrWhiteSpace(text))
                return result;

            text = text.Trim();

            foreach (Department department in Departments)
            {
                foreach (Employee employee in department.Employees)
                {
                    if (ContainsText(employee.FullName, text)
                        || ContainsText(employee.Position, text)
                        || ContainsText(employee.No, text))
                    {
                        result.Add(employee);
                    }
                }
            }

            return result;
        }

        // ---------------- Bonus ----------------

        public void ChangeEmployeeStatus(string employeeNo, EmployeeStatus status)
        {
            Employee employee = GetEmployee(employeeNo);
            Department department = GetDepartment(employee.DepartmentName);

            bool newStatusIsActive = status != EmployeeStatus.Blocked && status != EmployeeStatus.Resigned;

            // Passiv işçi yenidən aktiv olursa limitlər yoxlanılır
            if (!employee.IsActive() && newStatusIsActive)
            {
                if (department.ActiveEmployeeCount() + 1 > department.WorkerLimit)
                    throw new EmployeeLimitExceededException($"'{department.Name}' departamentində işçi limiti ({department.WorkerLimit}) dolub.");
                if (department.CalcTotalSalary() + employee.Salary > department.SalaryLimit)
                    throw new SalaryLimitExceededException($"'{department.Name}' departamentinin maaş limiti ({department.SalaryLimit}) aşılır.");
            }

            employee.Status = status;
        }

        public void ChangeDepartmentStatus(string departmentName, DepartmentStatus status)
        {
            Department department = GetDepartment(departmentName);
            department.Status = status;
        }

        public List<Employee> GetEmployeesByStatus(EmployeeStatus status)
        {
            List<Employee> result = new List<Employee>();

            foreach (Department department in Departments)
            {
                foreach (Employee employee in department.Employees)
                {
                    if (employee.Status == status)
                        result.Add(employee);
                }
            }

            return result;
        }

        public List<Department> GetDepartmentsByStatus(DepartmentStatus status)
        {
            List<Department> result = new List<Department>();

            foreach (Department department in Departments)
            {
                if (department.Status == status)
                    result.Add(department);
            }

            return result;
        }

        public void RemoveDepartment(string departmentName)
        {
            Department department = GetDepartment(departmentName);

            if (department.Employees.Length > 0)
                throw new InvalidDepartmentDataException($"'{department.Name}' departamentində işçilər var, silmək olmaz.");

            Departments.Remove(department);
        }

        // ---------------- Köməkçi metodlar ----------------

        private string GenerateEmployeeNo(string departmentName)
        {
            string prefix = departmentName.Trim().Substring(0, 2).ToUpper();
            return prefix + (_employeeCounter + 1);
        }

        private Department FindDepartment(string name)
        {
            foreach (Department department in Departments)
            {
                if (SameText(department.Name, name))
                    return department;
            }
            return null;
        }

        private Department GetDepartment(string name)
        {
            Department department = FindDepartment(name);
            if (department == null)
                throw new DepartmentNotFoundException($"'{name}' adlı departament tapılmadı.");
            return department;
        }

        private Employee FindEmployee(string no)
        {
            foreach (Department department in Departments)
            {
                foreach (Employee employee in department.Employees)
                {
                    if (SameText(employee.No, no))
                        return employee;
                }
            }
            return null;
        }

        private Employee GetEmployee(string no)
        {
            Employee employee = FindEmployee(no);
            if (employee == null)
                throw new EmployeeNotFoundException($"'{no}' nömrəli işçi tapılmadı.");
            return employee;
        }

        private bool SameText(string a, string b)
        {
            if (a == null || b == null)
                return false;
            return a.Trim().ToLower() == b.Trim().ToLower();
        }

        private bool ContainsText(string source, string text)
        {
            return source.ToLower().Contains(text.ToLower());
        }
    }
}
