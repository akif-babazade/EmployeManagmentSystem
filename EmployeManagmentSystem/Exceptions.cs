using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeManagmentSystem
{
    public class Exceptions
    {
        public class DepartmentNotFoundException : Exception // Axtarış zamanı tapılmayan departament üçün xüsusi istisna sinfi
        {
            public DepartmentNotFoundException(string message) : base(message)
            {
            }
        }
        public class EmployeeNotFoundException : Exception // Axtarış zamanı tapılmayan işçi üçün xüsusi istisna sinfi
        {
            public EmployeeNotFoundException(string message) : base(message)
            {
            }
        }
        public class EmployeeLimitExceededException : Exception // İşçi limitini aşan departament üçün xüsusi istisna sinfi
        {
            public EmployeeLimitExceededException(string message) : base(message)
            {
            }
        }
        public class SalaryLimitExceededException : Exception // Maaş limitini aşan departament üçün xüsusi istisna sinfi
        {
            public SalaryLimitExceededException(string message) : base(message)
            {
            }
        }
        public class InvalidDepartmentDataException : Exception // Departament məlumatları düzgün olmayan üçün xüsusi istisna sinfi
        {
            public InvalidDepartmentDataException(string message) : base(message)
            {
            }
            
        }
        public class DuplicateDepartmentException : Exception // Eyni adda ve ya eyni məlumatlarla departament əlavə etməyə çalışdıqda yaranan xüsusi istisna sinfi
        {
            public DuplicateDepartmentException(string message) : base(message)
            {
            }
        }
            
        }



    }
