using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeManagmentSystem
{
    internal class HumanResourceManager : IHumanREsourceManager
    {
        List<Department> IHumanREsourceManager.Departments { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public string AddDepartment()
        {
            throw new NotImplementedException();
        }

        public string AddEmployee()
        {
            throw new NotImplementedException();
        }

        public void Departments()
        {
            throw new NotImplementedException();
        }

        public string EditDepartment()
        {
            throw new NotImplementedException();
        }

        public void EditEmployee()
        {
            throw new NotImplementedException();
        }

        public void GetDepartments()
        {
            throw new NotImplementedException();
        }

        public List<Employees> GetEmployees(string search)
        {
            throw new NotImplementedException();
        }

        public string RemoveEmployee()
        {
            throw new NotImplementedException();
        }
    }
}
