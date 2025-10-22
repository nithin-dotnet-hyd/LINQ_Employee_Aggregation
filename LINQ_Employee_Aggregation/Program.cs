using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_Employee_Aggregation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>()
            {
            new Employee { Id = 1, Name = "Asha", Department = "HR", Salary = 35000, Age = 28 },
            new Employee { Id = 2, Name = "Ravi", Department = "IT", Salary = 110000, Age = 35 },
            new Employee { Id = 3, Name = "Maya", Department = "Finance", Salary = 40000, Age = 30 },
            new Employee { Id = 4, Name = "Suman", Department = "IT", Salary = 80000, Age = 29 },
            new Employee { Id = 5, Name = "Priya", Department = "HR", Salary = 50000, Age = 22 }
            };


            // Overall company stats
            int totalEmployees = employees.Count();
            decimal totalSalary = employees.Sum(e => e.Salary);
            decimal avgSalary = employees.Average(e => e.Salary);
            int youngestAge = employees.Min(e => e.Age);
            int oldestAge = employees.Max(e => e.Age);


            Console.WriteLine($"Total Employees: {totalEmployees}");
            Console.WriteLine($"Total Salary Payout: Rs. {totalSalary}");
            Console.WriteLine($"Average Salary: Rs. {avgSalary}");
            Console.WriteLine($"Youngest Employee Age: {youngestAge}");
            Console.WriteLine($"Oldest Employee Age: {oldestAge}");


            Console.WriteLine();
            Console.WriteLine("Department-wise Summary:");
            Console.WriteLine("-----------------------------------");


            // Department-wise grouping
            var deptSummary = employees.GroupBy(e => e.Department);


            foreach (var dept in deptSummary)
            {
                int count = dept.Count();
                decimal avg = dept.Average(e => e.Salary);
                decimal min = dept.Min(e => e.Salary);
                decimal max = dept.Max(e => e.Salary);


                Console.WriteLine($"{dept.Key} -> Count: {count}, Avg Salary: Rs. {avg}, Min: Rs. {min}, Max: Rs. {max}");
            }


            Console.ReadLine();
        }
        }
}
