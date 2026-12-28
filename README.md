# Employee Management System

C# (.NET 10) konsol tətbiqi: departament və işçilərin idarə olunması.

## Qovluq strukturu
- `Models/` — `Employee`, `Department`
- `Enums/` — `EmployeeStatus`, `DepartmentStatus`
- `Exceptions/` — xüsusi exception sinifləri
- `Interfaces/` — `IHumanResourceManager`
- `Services/` — `HumanResourceManager`
- `Program.cs` — konsol menyusu

## Əsas qaydalar
- İşçi nömrəsi: departamentin ilk 2 hərfi + sıra nömrəsi (1001-dən başlayır), məs. `MA1035`
- Maaş minimum 250, vəzifə minimum 2 simvol
- Blocked/Resigned işçilər aktiv sayılmır (limitlərə və orta maaşa daxil deyil)
- Inactive departamentə işçi əlavə etmək olmaz
- İşçisi olan departamenti silmək olmaz

## İşə salmaq
```
dotnet run --project EmployeManagmentSystem
```
