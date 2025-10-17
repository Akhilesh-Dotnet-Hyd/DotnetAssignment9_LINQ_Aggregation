using System;
using System.Collections.Generic;
using System.Linq;

public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Department { get; set; }
    public decimal Salary { get; set; }
    public int Age { get; set; }
}

class Program
{
    static void Main()
    {
        List<Employee> employees = new List<Employee>()
        {
            new Employee { Id = 1, Name = "Akhil", Department = "HR", Salary = 50000, Age = 25 },
            new Employee { Id = 2, Name = "Kiran", Department = "HR", Salary = 35000, Age = 28 },
            new Employee { Id = 3, Name = "Ravi", Department = "IT", Salary = 80000, Age = 30 },
            new Employee { Id = 4, Name = "Divya", Department = "Finance", Salary = 60000, Age = 35 },
            new Employee { Id = 5, Name = "Sneha", Department = "IT", Salary = 110000, Age = 27 },
            new Employee { Id = 6, Name = "Teja", Department = "Finance", Salary = 90000, Age = 45 },
            new Employee { Id = 7, Name = "Ramesh", Department = "HR", Salary = 70000, Age = 33 },
            new Employee { Id = 8, Name = "Manoj", Department = "IT", Salary = 55000, Age = 23 }
        };

        int totalEmployees = employees.Count();
        decimal totalSalary = employees.Sum(e => e.Salary);
        decimal avgSalary = employees.Average(e => e.Salary);
        int youngestAge = employees.Min(e => e.Age);
        int oldestAge = employees.Max(e => e.Age);

        Console.WriteLine($"Total Employees: {totalEmployees}");
        Console.WriteLine($"Total Salary Payout: {totalSalary}");
        Console.WriteLine($"Average Salary: {avgSalary}");
        Console.WriteLine($"Youngest Employee Age: {youngestAge}");
        Console.WriteLine($"Oldest Employee Age: {oldestAge}\n");
        Console.WriteLine("Department-wise Summary:\n");

        var deptSummary = employees
            .GroupBy(e => e.Department)
            .Select(g => new
            {
                Department = g.Key,
                Count = g.Count(),
                AvgSalary = g.Average(e => e.Salary),
                MinSalary = g.Min(e => e.Salary),
                MaxSalary = g.Max(e => e.Salary)
            });

        foreach (var d in deptSummary)
        {
            Console.WriteLine($"{d.Department}");
            Console.WriteLine($"Count: {d.Count}, Avg Salary: {d.AvgSalary}, Min: {d.MinSalary}, Max: {d.MaxSalary}\n");
        }
    }
}
