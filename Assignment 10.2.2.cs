/* Assignment 10.2.2
2. Write a program to create a list of employees. Consider a hard coded list. Display all employees who have salary more than $5000 and age < 30.
*/

namespace Assignment_10._2._2
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class Employee
    {
        public string? Name { get; set; }
        public int Age { get; set; }
        public double Salary { get; set; }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>
            {
                new Employee { Name = "Alice", Age = 28, Salary = 6000 },
                new Employee { Name = "Bob", Age = 32, Salary = 4500 },
                new Employee { Name = "Charlie", Age = 25, Salary = 5200 },
                new Employee { Name = "David", Age = 29, Salary = 4800 },
                new Employee { Name = "Eve", Age = 35, Salary = 7000 }
            };

            var filteredEmployees = from emp in employees
                                    where emp.Salary > 5000 && emp.Age < 30
                                    select emp;

            Console.WriteLine("Employees with salary > $5000 and age < 30:");
            foreach (var emp in filteredEmployees)
            {
                Console.WriteLine($"Name: {emp.Name}, Age: {emp.Age}, Salary: {emp.Salary}");
            }
        }
    }
}