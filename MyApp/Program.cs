


using MyApp;

List<Employee> employees = new List<Employee>
{
    new Employee { Id = 1, FirstName = "John", LastName = "Doe", Age = 30, Gender = Gender.Male, Status = Status.Active, DateOfStart = new DateTime(2020, 1, 1), DateOfFinish = new DateTime(2022, 12, 31) },
    new Employee { Id = 2, FirstName = "Jane", LastName = "Smith", Age = 25, Gender = Gender.Female, Status = Status.Active, DateOfStart = new DateTime(2021, 5, 1), DateOfFinish = new DateTime(2023, 4, 30) },
    new Employee { Id = 3, FirstName = "Bob", LastName = "Johnson", Age = 40, Gender = Gender.Male, Status = Status.Inactive, DateOfStart = new DateTime(2019, 3, 1), DateOfFinish = new DateTime(2021, 2, 28) },
    new Employee { Id = 4, FirstName = "Alice", LastName = "Williams", Age = 35, Gender = Gender.Female, Status = Status.Active, DateOfStart = new DateTime(2020, 8, 1), DateOfFinish = new DateTime(2022, 7, 31) },
    new Employee { Id = 5, FirstName = "Charlie", LastName = "Brown", Age = 28, Gender = Gender.Male, Status = Status.Active, DateOfStart = new DateTime(2021, 10, 1), DateOfFinish = new DateTime(2023, 9, 30) }
};

// // 1
// Console.WriteLine("Male Employees:");
// var maleEmployees = employees.Where(e => e.Gender == Gender.Male);

// var maleEmployeeNames2 = from e in employees
//                         where e.Gender == Gender.Male
//                         select e;

// Console.WriteLine("-------------------");
// foreach (var employee in maleEmployees)
// {
//     Console.WriteLine($"{employee.FirstName} {employee.LastName}");
// }
// Console.WriteLine("-------------------");
// foreach (var employee in maleEmployeeNames2)
// {
//     Console.WriteLine($"{employee.FirstName} {employee.LastName}");
// }

// // 2
// Console.WriteLine("Inactive Employees:");

// var inactiveEmployees = employees.Where(e => e.Status == Status.Inactive);

// var inactiveEmployees2 = from e in employees
//                         where e.Status == Status.Inactive
//                         select e;

// Console.WriteLine("---------------------");
// foreach (var e in inactiveEmployees)
// {
//     Console.WriteLine($"{e.FirstName} {e.LastName}");
// }

// Console.WriteLine("---------------------");
// foreach (var e in inactiveEmployees2)
// {
//     Console.WriteLine($"{e.FirstName} {e.LastName}");
// }

// // 3
// var adultEmployees = employees.Where(e => e.Age > DateTime.Now.Year - 2000);

// var adultEmployees2 = from e in employees
//                         where e.Age > DateTime.Now.Year - 2000
//                         select e;

// Console.WriteLine("-----------------------");
// foreach (var e in adultEmployees)
// {
//     Console.WriteLine($"{e.FirstName} {e.LastName}");
// }

// Console.WriteLine("-----------------------");
// foreach (var e in adultEmployees2)
// {
//     Console.WriteLine($"{e.FirstName} {e.LastName}");
// }


// // 4
// var activeEmployees = employees.Where(e => e.Age > 20 && e.Status == Status.Active);

// var activeEmployees2 = from e in employees
//                         where e.Age > 20 && e.Status == Status.Active
//                         select e;

// Console.WriteLine("-----------------------");
// foreach (var e in activeEmployees)
// {
//     Console.WriteLine($"{e.FirstName} {e.LastName}");
// }

// Console.WriteLine("-----------------------");
// foreach (var e in activeEmployees2)
// {
//     Console.WriteLine($"{e.FirstName} {e.LastName}");
// }


// // 5
// var sEmployees = employees.Where(e => e.DateOfStart.Year -(DateTime.Now.Year - e.Age) == 16);

// var sEmployees2 = from e in employees
//                         where e.DateOfStart.Year -(DateTime.Now.Year - e.Age) == 16
//                         select e;

// Console.WriteLine("-----------------------");
// foreach (var e in sEmployees)
// {
//     Console.WriteLine($"{e.FirstName} {e.LastName}");
// }

// Console.WriteLine("-----------------------");
// foreach (var e in sEmployees2)
// {
//     Console.WriteLine($"{e.FirstName} {e.LastName}");
// }



// // 6
// var aEmployees = employees.Where(e => e.DateOfStart.Year -(DateTime.Now.Year - e.Age) > 18);

// var bEmployees2 = from e in employees
//                         where e.DateOfStart.Year -(DateTime.Now.Year - e.Age) > 18
//                         select e;

// Console.WriteLine("-----------------------");
// foreach (var e in aEmployees)
// {
//     Console.WriteLine($"{e.FirstName} {e.LastName}");
// }

// Console.WriteLine("-----------------------");
// foreach (var e in bEmployees2)
// {
//     Console.WriteLine($"{e.FirstName} {e.LastName}");
// }


// // 7
// var aEmployees = employees.Where(e => e.FirstName.StartsWith("A") || e.FirstName.StartsWith("I"));

// var aEmployees2 = from e in employees
//                         where e.FirstName.StartsWith("A") || e.FirstName.StartsWith("I")
//                         select e;

// Console.WriteLine("-----------------------");
// foreach (var e in aEmployees)
// {
//     Console.WriteLine($"{e.FirstName} {e.LastName}");
// }

// Console.WriteLine("-----------------------");
// foreach (var e in aEmployees2)
// {
//     Console.WriteLine($"{e.FirstName} {e.LastName}");
// }


// // 8
// var bEmployees = employees.Where(e => e.FirstName[0] == e.LastName[0]);

// var bEmployees2 = from e in employees
//                         where e.FirstName[0] == e.LastName[0]
//                         select e;

// Console.WriteLine("-----------------------");
// foreach (var e in bEmployees)
// {
//     Console.WriteLine($"{e.FirstName} {e.LastName}");
// }

// Console.WriteLine("-----------------------");
// foreach (var e in bEmployees2)
// {
//     Console.WriteLine($"{e.FirstName} {e.LastName}");
// }

// // 9
// var bEmployees = employees.Where(e => e.Age == 18).ToList();

// var bEmployees2 = from e in employees
//                         where e.Age == 18
//                         select e;

// Console.WriteLine("-----------------------");
// foreach (var e in bEmployees)
// {
//     Console.WriteLine($"{e.FirstName} {e.LastName}");
// }

// Console.WriteLine("-----------------------");
// foreach (var e in bEmployees2)
// {
//     Console.WriteLine($"{e.FirstName} {e.LastName}");
// }


// // 10
// var cEmployees = employees.Where(s => s.Gender != Gender.Female &&
//                 s.Status == Status.Active &&
//                 (s.DateOfFinish - s.DateOfStart).TotalDays > 730 &&
//                 s.Age < 16)
//     .ToList();

// var cEmployees2 = from e in employees
//                   where e.Gender != Gender.Female &&
//                 e.Status == Status.Active &&
//                 (e.DateOfFinish - e.DateOfStart).TotalDays > 730 &&
//                   e.Age < 16
//                   select e;

// Console.WriteLine("-----------------------");
// foreach (var e in cEmployees)
// {
//     Console.WriteLine($"{e.FirstName} {e.LastName}");
// }

// Console.WriteLine("-----------------------");
// foreach (var e in cEmployees2)
// {
//     Console.WriteLine($"{e.FirstName} {e.LastName}");
// }