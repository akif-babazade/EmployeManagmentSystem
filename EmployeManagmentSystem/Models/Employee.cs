using EmployeManagmentSystem.Enums;
using EmployeManagmentSystem.Exceptions;

namespace EmployeManagmentSystem.Models
{
    public class Employee
    {
        public const int MinSalary = 250;
        public const int MinPositionLength = 2;

        private string _fullName = string.Empty;
        private string _position = string.Empty;
        private decimal _salary;

        // Nömrəni yalnız sistem (HumanResourceManager) təyin edir
        public string No { get; internal set; } = string.Empty;

        public string FullName
        {
            get => _fullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new InvalidEmployeeDataException("İşçinin adı və soyadı boş ola bilməz.");
                _fullName = value.Trim();
            }
        }

        public string Position
        {
            get => _position;
            set
            {
                if (value == null || value.Trim().Length < MinPositionLength)
                    throw new InvalidEmployeeDataException($"Vəzifə minimum {MinPositionLength} simvoldan ibarət olmalıdır.");
                _position = value.Trim();
            }
        }

        public decimal Salary
        {
            get => _salary;
            set
            {
                if (value < MinSalary)
                    throw new InvalidEmployeeDataException($"Maaş {MinSalary}-dən aşağı ola bilməz.");
                _salary = value;
            }
        }

        public string DepartmentName { get; internal set; } = string.Empty;

        public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;

        // Blocked və Resigned statusunda olan işçi aktiv sayılmır
        public bool IsActive => Status != EmployeeStatus.Blocked && Status != EmployeeStatus.Resigned;

        public Employee(string fullName, string position, decimal salary, string departmentName)
        {
            FullName = fullName;
            Position = position;
            Salary = salary;
            DepartmentName = departmentName;
            Status = EmployeeStatus.Active;
        }

        public override string ToString() =>
            $"{No,-8} {FullName,-22} {Position,-18} {Salary,10:0.##}  {DepartmentName,-14} {Status}";
    }
}
