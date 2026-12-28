using EmployeManagmentSystem.Enums;
using EmployeManagmentSystem.Exceptions;

namespace EmployeManagmentSystem.Models
{
    public class Department
    {
        public const int MinNameLength = 2;
        public const int MinWorkerLimit = 1;
        public const int MinSalaryLimit = 250;

        private string _name = string.Empty;
        private int _workerLimit;
        private decimal _salaryLimit;

        public string Name
        {
            get => _name;
            set
            {
                if (value == null || value.Trim().Length < MinNameLength)
                    throw new InvalidDepartmentDataException($"Departament adı minimum {MinNameLength} simvoldan ibarət olmalıdır.");
                _name = value.Trim();
            }
        }

        public int WorkerLimit
        {
            get => _workerLimit;
            set
            {
                if (value < MinWorkerLimit)
                    throw new InvalidDepartmentDataException($"İşçi limiti minimum {MinWorkerLimit} ola bilər.");
                _workerLimit = value;
            }
        }

        public decimal SalaryLimit
        {
            get => _salaryLimit;
            set
            {
                if (value < MinSalaryLimit)
                    throw new InvalidDepartmentDataException($"Maaş limiti minimum {MinSalaryLimit} ola bilər.");
                _salaryLimit = value;
            }
        }

        public Employee[] Employees { get; private set; } = Array.Empty<Employee>();

        public DepartmentStatus Status { get; set; } = DepartmentStatus.Active;

        public Department(string name, int workerLimit, decimal salaryLimit)
        {
            Name = name;
            WorkerLimit = workerLimit;
            SalaryLimit = salaryLimit;
            Status = DepartmentStatus.Active;
        }

        // Aktiv işçilərin sayı (Blocked/Resigned sayılmır)
        public int ActiveEmployeeCount() => Employees.Count(e => e.IsActive);

        // Aktiv işçilərin ümumi maaşı
        public decimal CalcTotalSalary() => Employees.Where(e => e.IsActive).Sum(e => e.Salary);

        // Aktiv işçilərin orta maaşı
        public decimal CalcSalaryAverage()
        {
            var active = Employees.Where(e => e.IsActive).ToArray();
            return active.Length == 0 ? 0 : active.Sum(e => e.Salary) / active.Length;
        }

        internal void AddEmployee(Employee employee)
        {
            var newArray = new Employee[Employees.Length + 1];
            Array.Copy(Employees, newArray, Employees.Length);
            newArray[^1] = employee;
            Employees = newArray;
        }

        internal void RemoveEmployee(Employee employee)
        {
            Employees = Employees.Where(e => e != employee).ToArray();
        }
    }
}
