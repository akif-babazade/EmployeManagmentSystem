using EmployeManagmentSystem.Enums;
using EmployeManagmentSystem.Exceptions;

namespace EmployeManagmentSystem.Models
{
    public class Department
    {
        public const int MinNameLength = 2;
        public const int MinWorkerLimit = 1;
        public const int MinSalaryLimit = 250;

        private string _name;
        private int _workerLimit;
        private decimal _salaryLimit;

        public Employee[] Employees { get; private set; }
        public DepartmentStatus Status { get; set; }

        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < MinNameLength)
                    throw new InvalidDepartmentDataException($"Departament adı minimum {MinNameLength} simvoldan ibarət olmalıdır.");
                _name = value.Trim();
            }
        }

        public int WorkerLimit
        {
            get { return _workerLimit; }
            set
            {
                if (value < MinWorkerLimit)
                    throw new InvalidDepartmentDataException($"İşçi limiti minimum {MinWorkerLimit} ola bilər.");
                _workerLimit = value;
            }
        }

        public decimal SalaryLimit
        {
            get { return _salaryLimit; }
            set
            {
                if (value < MinSalaryLimit)
                    throw new InvalidDepartmentDataException($"Maaş limiti minimum {MinSalaryLimit} ola bilər.");
                _salaryLimit = value;
            }
        }

        public Department(string name, int workerLimit, decimal salaryLimit)
        {
            Name = name;
            WorkerLimit = workerLimit;
            SalaryLimit = salaryLimit;
            Status = DepartmentStatus.Active;
            Employees = new Employee[0];
        }

        // Aktiv işçilərin sayı
        public int ActiveEmployeeCount()
        {
            int count = 0;
            foreach (Employee employee in Employees)
            {
                if (employee.IsActive())
                    count++;
            }
            return count;
        }

        // Aktiv işçilərin ümumi maaşı
        public decimal CalcTotalSalary()
        {
            decimal total = 0;
            foreach (Employee employee in Employees)
            {
                if (employee.IsActive())
                    total += employee.Salary;
            }
            return total;
        }

        // Aktiv işçilərin orta maaşı
        public decimal CalcSalaryAverage()
        {
            int count = ActiveEmployeeCount();
            if (count == 0)
                return 0;
            return CalcTotalSalary() / count;
        }

        public void AddEmployee(Employee employee)
        {
            Employee[] newArray = new Employee[Employees.Length + 1];
            for (int i = 0; i < Employees.Length; i++)
                newArray[i] = Employees[i];
            newArray[newArray.Length - 1] = employee;
            Employees = newArray;
        }

        public void RemoveEmployee(Employee employee)
        {
            Employee[] newArray = new Employee[Employees.Length - 1];
            int index = 0;
            foreach (Employee item in Employees)
            {
                if (item != employee)
                {
                    newArray[index] = item;
                    index++;
                }
            }
            Employees = newArray;
        }
    }
}
