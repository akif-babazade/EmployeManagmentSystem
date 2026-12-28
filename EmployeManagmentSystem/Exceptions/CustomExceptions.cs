namespace EmployeManagmentSystem.Exceptions
{
    // Axtarılan departament mövcud olmadıqda
    public class DepartmentNotFoundException : Exception
    {
        public DepartmentNotFoundException(string message) : base(message) { }
        public DepartmentNotFoundException(string message, Exception inner) : base(message, inner) { }
    }

    // Axtarılan işçi mövcud olmadıqda
    public class EmployeeNotFoundException : Exception
    {
        public EmployeeNotFoundException(string message) : base(message) { }
        public EmployeeNotFoundException(string message, Exception inner) : base(message, inner) { }
    }

    // Departamentdə işçi sayı WorkerLimit-i keçdikdə
    public class EmployeeLimitExceededException : Exception
    {
        public EmployeeLimitExceededException(string message) : base(message) { }
        public EmployeeLimitExceededException(string message, Exception inner) : base(message, inner) { }
    }

    // İşçilərin ümumi maaşı SalaryLimit-i keçdikdə
    public class SalaryLimitExceededException : Exception
    {
        public SalaryLimitExceededException(string message) : base(message) { }
        public SalaryLimitExceededException(string message, Exception inner) : base(message, inner) { }
    }

    // İşçinin məlumatları düzgün olmadıqda
    public class InvalidEmployeeDataException : Exception
    {
        public InvalidEmployeeDataException(string message) : base(message) { }
        public InvalidEmployeeDataException(string message, Exception inner) : base(message, inner) { }
    }

    // Departamentin məlumatları düzgün olmadıqda
    public class InvalidDepartmentDataException : Exception
    {
        public InvalidDepartmentDataException(string message) : base(message) { }
        public InvalidDepartmentDataException(string message, Exception inner) : base(message, inner) { }
    }

    // Eyni adda departament yaradılmaq istənildikdə
    public class DuplicateDepartmentException : Exception
    {
        public DuplicateDepartmentException(string message) : base(message) { }
        public DuplicateDepartmentException(string message, Exception inner) : base(message, inner) { }
    }

    // Eyni işçi nömrəsi ilə təkrar işçi əlavə olunmaq istənildikdə
    public class DuplicateEmployeeException : Exception
    {
        public DuplicateEmployeeException(string message) : base(message) { }
        public DuplicateEmployeeException(string message, Exception inner) : base(message, inner) { }
    }
}
