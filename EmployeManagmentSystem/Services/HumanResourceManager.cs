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
            // Konstruktor məlumatları yoxlayır və InvalidDepartmentDataException atır
            var department = new Department(name, workerLimit, salaryLimit);

            if (FindDepartment(department.Name) != null)
                throw new DuplicateDepartmentException($"'{department.Name}' adlı departament artıq mövcuddur.");

            Departments.Add(department);
        }

        public List<Department> GetDepartments() => Departments.ToList();

        public void EditDepartment(string oldName, string newName)
        {
            Department department = GetDepartment(oldName);

            if (newName == null || newName.Trim().Length < Department.MinNameLength)
                throw new InvalidDepartmentDataException($"Departament adı minimum {Department.MinNameLength} simvoldan ibarət olmalıdır.");

            var existing = FindDepartment(newName);
            if (existing != null && existing != department)
                throw new DuplicateDepartmentException($"'{newName.Trim()}' adlı departament artıq mövcuddur.");

            department.Name = newName;
            foreach (var employee in department.Employees)
                employee.DepartmentName = department.Name;
        }

        public Employee AddEmployee(string fullName, string position, decimal salary, string departmentName)
        {
            Department department = GetDepartment(departmentName);

            if (department.Status == DepartmentStatus.Inactive)
                throw new InvalidDepartmentDataException($"'{department.Name}' departamenti Inactive statusundadır, işçi əlavə etmək olmaz.");

            // Məlumatlar düzgün deyilsə InvalidEmployeeDataException atılır
            var employee = new Employee(fullName, position, salary, department.Name);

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
            Employee employee = department.Employees.FirstOrDefault(e => SameText(e.No, employeeNo))
                ?? throw new EmployeeNotFoundException($"'{departmentName}' departamentində '{employeeNo}' nömrəli işçi tapılmadı.");

            department.RemoveEmployee(employee);
        }

        public void EditEmployee(string employeeNo, decimal newSalary, string newPosition)
        {
            Employee employee = GetEmployee(employeeNo);
            Department department = GetDepartment(employee.DepartmentName);

            // Yeni məlumatların düzgünlüyünü yoxlamaq üçün müvəqqəti işçi
            var check = new Employee(employee.FullName, newPosition, newSalary, employee.DepartmentName);

            if (employee.IsActive)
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
            text = (text ?? string.Empty).Trim();
            if (text.Length == 0)
                return new List<Employee>();

            return Departments
                .SelectMany(d => d.Employees)
                .Where(e => ContainsText(e.FullName, text)
                         || ContainsText(e.Position, text)
                         || ContainsText(e.No, text))
                .ToList();
        }

        // ---------------- Bonus ----------------

        public void ChangeEmployeeStatus(string employeeNo, EmployeeStatus status)
        {
            if (!Enum.IsDefined(status))
                throw new InvalidEmployeeDataException("Yanlış işçi statusu.");

            Employee employee = GetEmployee(employeeNo);
            Department department = GetDepartment(employee.DepartmentName);

            bool becomesActive = !employee.IsActive && status != EmployeeStatus.Blocked && status != EmployeeStatus.Resigned;
            if (becomesActive)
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
            if (!Enum.IsDefined(status))
                throw new InvalidDepartmentDataException("Yanlış departament statusu.");

            GetDepartment(departmentName).Status = status;
        }

        public List<Employee> GetEmployeesByStatus(EmployeeStatus status) =>
            Departments.SelectMany(d => d.Employees).Where(e => e.Status == status).ToList();

        public List<Department> GetDepartmentsByStatus(DepartmentStatus status) =>
            Departments.Where(d => d.Status == status).ToList();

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
            string prefix = departmentName.Trim().Substring(0, 2).ToUpperInvariant();
            return prefix + (_employeeCounter + 1);
        }

        private Department? FindDepartment(string? name) =>
            Departments.FirstOrDefault(d => SameText(d.Name, name));

        private Department GetDepartment(string? name) =>
            FindDepartment(name) ?? throw new DepartmentNotFoundException($"'{name}' adlı departament tapılmadı.");

        private Employee? FindEmployee(string? no) =>
            Departments.SelectMany(d => d.Employees).FirstOrDefault(e => SameText(e.No, no));

        private Employee GetEmployee(string? no) =>
            FindEmployee(no) ?? throw new EmployeeNotFoundException($"'{no}' nömrəli işçi tapılmadı.");

        private static bool SameText(string? a, string? b) =>
            a != null && b != null && string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);

        private static bool ContainsText(string source, string text) =>
            source.Contains(text, StringComparison.OrdinalIgnoreCase);
    }
}
