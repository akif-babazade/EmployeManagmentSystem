# Employee Management System

Sadə C# (.NET 10) konsol proqramı. Departamentlər və işçilər əlavə etmək, dəyişmək, silmək və axtarmaq olur.

## Fayllar
- `Models/` — `Employee` (işçi) və `Department` (departament)
- `Enums/` — statuslar (`EmployeeStatus`, `DepartmentStatus`)
- `Exceptions/` — xəta növləri
- `Interfaces/` — `IHumanResourceManager`
- `Services/` — `HumanResourceManager` (əsas iş məntiqi)
- `Program.cs` — menyu

## Qaydalar
- İşçi nömrəsi = departamentin ilk 2 hərfi + sıra nömrəsi. Məsələn: `MA1001`
- Minimum maaş 250, vəzifə ən az 2 hərf
- Blocked və Resigned işçilər say və maaş limitinə daxil deyil
- Inactive departamentə işçi əlavə etmək olmaz
- İçində işçi olan departamenti silmək olmaz

## İşə salmaq
```
dotnet run --project EmployeManagmentSystem
```
