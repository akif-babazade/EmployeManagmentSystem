using System.Text;
using EmployeManagmentSystem.Enums;
using EmployeManagmentSystem.Exceptions;
using EmployeManagmentSystem.Models;
using EmployeManagmentSystem.Services;

namespace EmployeManagmentSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            HumanResourceManager hr = new HumanResourceManager();
            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = ReadLine("Seçim: ");

                try
                {
                    switch (choice)
                    {
                        case "1": AddDepartment(hr); break;
                        case "2": ShowDepartments(hr.GetDepartments()); break;
                        case "3": EditDepartment(hr); break;
                        case "4": AddEmployee(hr); break;
                        case "5": RemoveEmployee(hr); break;
                        case "6": EditEmployee(hr); break;
                        case "7": SearchEmployees(hr); break;
                        case "8": ChangeEmployeeStatus(hr); break;
                        case "9": ChangeDepartmentStatus(hr); break;
                        case "10": ShowEmployeesByStatus(hr); break;
                        case "11": ShowDepartmentsByStatus(hr); break;
                        case "12": RemoveDepartment(hr); break;
                        case "0": running = false; break;
                        default: Console.WriteLine("Yanlış seçim."); break;
                    }
                }
                catch (DepartmentNotFoundException ex) { Error("Departament tapılmadı", ex); }
                catch (EmployeeNotFoundException ex) { Error("İşçi tapılmadı", ex); }
                catch (EmployeeLimitExceededException ex) { Error("İşçi limiti aşıldı", ex); }
                catch (SalaryLimitExceededException ex) { Error("Maaş limiti aşıldı", ex); }
                catch (InvalidEmployeeDataException ex) { Error("İşçi məlumatı yanlışdır", ex); }
                catch (InvalidDepartmentDataException ex) { Error("Departament məlumatı yanlışdır", ex); }
                catch (DuplicateDepartmentException ex) { Error("Təkrar departament", ex); }
                catch (DuplicateEmployeeException ex) { Error("Təkrar işçi", ex); }
                catch (Exception ex) { Error("Gözlənilməz xəta", ex); }
            }
        }

        // ---------------- Əməliyyatlar ----------------

        static void AddDepartment(HumanResourceManager hr)
        {
            string name = ReadLine("Departamentin adı: ");
            int workerLimit = ReadInt("İşçi limiti: ");
            decimal salaryLimit = ReadDecimal("Maaş limiti (ümumi): ");
            hr.AddDepartment(name, workerLimit, salaryLimit);
            Console.WriteLine("Departament əlavə edildi.");
        }

        static void EditDepartment(HumanResourceManager hr)
        {
            string oldName = ReadLine("Köhnə ad: ");
            string newName = ReadLine("Yeni ad: ");
            hr.EditDepartment(oldName, newName);
            Console.WriteLine("Departament yeniləndi.");
        }

        static void AddEmployee(HumanResourceManager hr)
        {
            string department = ReadLine("Departamentin adı: ");
            string fullName = ReadLine("Ad və soyad: ");
            string position = ReadLine("Vəzifə: ");
            decimal salary = ReadDecimal("Maaş: ");
            Employee employee = hr.AddEmployee(fullName, position, salary, department);
            Console.WriteLine("İşçi əlavə edildi. Nömrəsi: " + employee.No);
        }

        static void RemoveEmployee(HumanResourceManager hr)
        {
            string no = ReadLine("İşçi nömrəsi: ");
            string department = ReadLine("Departamentin adı: ");
            hr.RemoveEmployee(no, department);
            Console.WriteLine("İşçi silindi.");
        }

        static void EditEmployee(HumanResourceManager hr)
        {
            string no = ReadLine("İşçi nömrəsi: ");
            decimal salary = ReadDecimal("Yeni maaş: ");
            string position = ReadLine("Yeni vəzifə: ");
            hr.EditEmployee(no, salary, position);
            Console.WriteLine("İşçi yeniləndi.");
        }

        static void SearchEmployees(HumanResourceManager hr)
        {
            string text = ReadLine("Axtarış (ad, vəzifə və ya nömrə): ");
            ShowEmployees(hr.Search(text));
        }

        static void ChangeEmployeeStatus(HumanResourceManager hr)
        {
            string no = ReadLine("İşçi nömrəsi: ");
            EmployeeStatus status = ReadEmployeeStatus();
            hr.ChangeEmployeeStatus(no, status);
            Console.WriteLine("İşçinin statusu dəyişdirildi.");
        }

        static void ChangeDepartmentStatus(HumanResourceManager hr)
        {
            string name = ReadLine("Departamentin adı: ");
            DepartmentStatus status = ReadDepartmentStatus();
            hr.ChangeDepartmentStatus(name, status);
            Console.WriteLine("Departamentin statusu dəyişdirildi.");
        }

        static void ShowEmployeesByStatus(HumanResourceManager hr)
        {
            EmployeeStatus status = ReadEmployeeStatus();
            ShowEmployees(hr.GetEmployeesByStatus(status));
        }

        static void ShowDepartmentsByStatus(HumanResourceManager hr)
        {
            DepartmentStatus status = ReadDepartmentStatus();
            ShowDepartments(hr.GetDepartmentsByStatus(status));
        }

        static void RemoveDepartment(HumanResourceManager hr)
        {
            string name = ReadLine("Departamentin adı: ");
            hr.RemoveDepartment(name);
            Console.WriteLine("Departament silindi.");
        }

        // ---------------- Çıxış ----------------

        static void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("===== İşçi İdarəetmə Sistemi =====");
            Console.WriteLine(" 1. Departament əlavə et");
            Console.WriteLine(" 2. Departamentlərə bax");
            Console.WriteLine(" 3. Departamentin adını dəyiş");
            Console.WriteLine(" 4. İşçi əlavə et");
            Console.WriteLine(" 5. İşçini sil");
            Console.WriteLine(" 6. İşçinin maaş və vəzifəsini dəyiş");
            Console.WriteLine(" 7. İşçi axtar");
            Console.WriteLine(" 8. İşçinin statusunu dəyiş");
            Console.WriteLine(" 9. Departamentin statusunu dəyiş");
            Console.WriteLine("10. Statusa görə işçilər");
            Console.WriteLine("11. Statusa görə departamentlər");
            Console.WriteLine("12. Departamenti sil");
            Console.WriteLine(" 0. Çıxış");
        }

        static void ShowDepartments(List<Department> departments)
        {
            if (departments.Count == 0)
            {
                Console.WriteLine("Departament tapılmadı.");
                return;
            }

            Console.WriteLine("Ad | Status | İşçi (aktiv/limit) | Maaş (cəmi/limit) | Orta maaş");
            foreach (Department d in departments)
            {
                Console.WriteLine($"{d.Name} | {d.Status} | {d.ActiveEmployeeCount()}/{d.WorkerLimit} | " +
                                  $"{d.CalcTotalSalary():0.##}/{d.SalaryLimit:0.##} | {d.CalcSalaryAverage():0.##}");
            }
        }

        static void ShowEmployees(List<Employee> employees)
        {
            if (employees.Count == 0)
            {
                Console.WriteLine("İşçi tapılmadı.");
                return;
            }

            Console.WriteLine($"{"No",-8} {"Ad Soyad",-22} {"Vəzifə",-18} {"Maaş",10}  {"Departament",-14} Status");
            foreach (Employee e in employees)
                Console.WriteLine(e);
        }

        static void Error(string title, Exception ex)
        {
            Console.WriteLine($"[Xəta] {title}: {ex.Message}");
        }

        // ---------------- Daxiletmə ----------------

        static string ReadLine(string prompt)
        {
            Console.Write(prompt);
            string line = Console.ReadLine();
            if (line == null)
                Environment.Exit(0); // giriş bitdi
            return line.Trim();
        }

        static int ReadInt(string prompt)
        {
            int value;
            while (!int.TryParse(ReadLine(prompt), out value))
                Console.WriteLine("Tam ədəd daxil edin.");
            return value;
        }

        static decimal ReadDecimal(string prompt)
        {
            decimal value;
            while (!decimal.TryParse(ReadLine(prompt), out value))
                Console.WriteLine("Ədəd daxil edin.");
            return value;
        }

        static EmployeeStatus ReadEmployeeStatus()
        {
            while (true)
            {
                Console.WriteLine("Status:");
                Console.WriteLine("  1. Active");
                Console.WriteLine("  2. OnLeave");
                Console.WriteLine("  3. Resigned");
                Console.WriteLine("  4. Blocked");

                switch (ReadLine("Seçim: "))
                {
                    case "1": return EmployeeStatus.Active;
                    case "2": return EmployeeStatus.OnLeave;
                    case "3": return EmployeeStatus.Resigned;
                    case "4": return EmployeeStatus.Blocked;
                    default: Console.WriteLine("Yanlış seçim."); break;
                }
            }
        }

        static DepartmentStatus ReadDepartmentStatus()
        {
            while (true)
            {
                Console.WriteLine("Status:");
                Console.WriteLine("  1. Active");
                Console.WriteLine("  2. Inactive");

                switch (ReadLine("Seçim: "))
                {
                    case "1": return DepartmentStatus.Active;
                    case "2": return DepartmentStatus.Inactive;
                    default: Console.WriteLine("Yanlış seçim."); break;
                }
            }
        }
    }
}
