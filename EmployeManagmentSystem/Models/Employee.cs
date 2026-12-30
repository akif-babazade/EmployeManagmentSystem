using EmployeManagmentSystem.Enums;
using EmployeManagmentSystem.Exceptions;

namespace EmployeManagmentSystem.Models
{
    public class Employee
    {
        public const int MinSalary = 250;
        public const int MinPositionLength = 2;

        private string _fullName;
        private string _position;
        private decimal _salary;

        public string No { get; set; }
        public string DepartmentName { get; set; }
        public EmployeeStatus Status { get; set; }

        public string FullName
        {
            get { return _fullName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new InvalidEmployeeDataException("İşçinin adı və soyadı boş ola bilməz.");
                _fullName = value.Trim();
            }
        }

        public string Position
        {
            get { return _position; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < MinPositionLength)
                    throw new InvalidEmployeeDataException($"Vəzifə minimum {MinPositionLength} simvoldan ibarət olmalıdır.");
                _position = value.Trim();
            }
        }

        public decimal Salary
        {
            get { return _salary; }
            set
            {
                if (value < MinSalary)
                    throw new InvalidEmployeeDataException($"Maaş {MinSalary}-dən aşağı ola bilməz.");
                _salary = value;
            }
        }

        // Blocked və Resigned statusunda olan işçi aktiv sayılmır
        public bool IsActive()
        {
            return Status != EmployeeStatus.Blocked && Status != EmployeeStatus.Resigned;
        }

        public Employee(string fullName, string position, decimal salary, string departmentName)
        {
            FullName = fullName;
            Position = position;
            Salary = salary;
            DepartmentName = departmentName;
            Status = EmployeeStatus.Active;
        }

        public override string ToString()
        {
            return $"{No,-8} {FullName,-22} {Position,-18} {Salary,10:0.##}  {DepartmentName,-14} {Status}";
        }
    }
}
