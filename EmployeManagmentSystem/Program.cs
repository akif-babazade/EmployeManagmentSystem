using EmployeManagmentSystem;

class Program
{
    static void Main(string[] args)
    {

        try
        {
            HumanResourceManager hrManager = new HumanResourceManager();
            hrManager.AddDepartment();
            hrManager.GetDepartments();
            hrManager.EditDepartment();
            hrManager.AddEmployee();
            hrManager.RemoveEmployee();
            hrManager.EditEmployee();
            hrManager.GetEmployees("John");
        }
        catch (Exceptions.DepartmentNotFoundException ex)
        {
            Console.WriteLine($"Department not found: {ex.Message}");
        }
        catch (Exceptions.EmployeeNotFoundException ex)
        {
            Console.WriteLine($"Employee not found: {ex.Message}");
        }
        catch (Exceptions.EmployeeLimitExceededException ex)
        {
            Console.WriteLine($"Employee limit exceeded: {ex.Message}");
        }
        catch (Exceptions.SalaryLimitExceededException ex)
        {
            Console.WriteLine($"Salary limit exceeded: {ex.Message}");
        }
        catch (Exceptions.InvalidDepartmentDataException ex)
        {
            Console.WriteLine($"Invalid department data: {ex.Message}");
        }
        catch (Exceptions.DuplicateDepartmentException ex)
        {
            Console.WriteLine($"Duplicate department: {ex.Message}");
        }


        Employees employee1 = new Employees()
        {
            FullName = "John Doe",
            Position = "Software Engineer",
            Salary = 60000,
            DepartmentName = "IT",
            Status = EmployeeStatus.Active,
            No = 1
        };

        Employees employee2 = new Employees()
        {
            FullName = "Jane Smith",
            Position = "HR Manager",
            Salary = 75000,
            DepartmentName = "HR",
            Status = EmployeeStatus.OnLeave,
            No = 2
        };

        Employees employee3 = new Employees()
        {
            FullName = "Alice Johnson",
            Position = "Marketing Specialist",
            Salary = 55000,
            DepartmentName = "Marketing",
            Status = EmployeeStatus.Resigned,
            No = 3
        };
        Console.WriteLine($"Employee 1: {employee1.FullName}, Position: {employee1.Position}, Salary: {employee1.Salary}, Department: {employee1.DepartmentName}, Status: {employee1.Status}, No: {employee1.No}");
        Console.WriteLine($"Employee 2: {employee2.FullName}, Position: {employee2.Position}, Salary: {employee2.Salary}, Department: {employee2.DepartmentName}, Status: {employee2.Status}, No: {employee2.No}");
        Console.WriteLine($"Employee 3: {employee3.FullName}, Position: {employee3.Position}, Salary: {employee3.Salary}, Department: {employee3.DepartmentName}, Status: {employee3.Status}, No: {employee3.No}");
    }
    
}

public enum EmployeeStatus
{
    Active,
    OnLeave,
    Resigned,
    Blocked,
}
public enum DepartmentStatus
{
    Active,
    Inactive,
}