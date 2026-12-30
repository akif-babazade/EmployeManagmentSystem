namespace EmployeManagmentSystem.Exceptions
{
    public class DepartmentNotFoundException : Exception
    {
        public DepartmentNotFoundException(string message) : base(message) { }
    }

    public class EmployeeNotFoundException : Exception
    {
        public EmployeeNotFoundException(string message) : base(message) { }
    }

    public class EmployeeLimitExceededException : Exception
    {
        public EmployeeLimitExceededException(string message) : base(message) { }
    }

    public class SalaryLimitExceededException : Exception
    {
        public SalaryLimitExceededException(string message) : base(message) { }
    }

    public class InvalidEmployeeDataException : Exception
    {
        public InvalidEmployeeDataException(string message) : base(message) { }
    }

    public class InvalidDepartmentDataException : Exception
    {
        public InvalidDepartmentDataException(string message) : base(message) { }
    }

    public class DuplicateDepartmentException : Exception
    {
        public DuplicateDepartmentException(string message) : base(message) { }
    }

    public class DuplicateEmployeeException : Exception
    {
        public DuplicateEmployeeException(string message) : base(message) { }
    }
}
