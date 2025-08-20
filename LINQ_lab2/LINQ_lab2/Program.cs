using System;
using System.Collections.Generic;
using System.Linq;

namespace PeopleFilterApp
{
    // Define a class to represent a person
    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string DesignationPost { get; set; }
        public decimal Salary { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Create a list of people
            List<Person> people = new List<Person>
            {
                new Person { Name = "Enna", Age = 30, DesignationPost = "Project Manager", Salary = 30000 },
                new Person { Name = "Meena", Age = 28, DesignationPost = "Developer", Salary = 20000 },
                new Person { Name = "Deena", Age = 35, DesignationPost = "Project Manager", Salary = 26000 },
                new Person { Name = "Chika", Age = 40, DesignationPost = "Project Manager", Salary = 24000 },
                new Person { Name = "Pika", Age = 25, DesignationPost = "QA Engineer", Salary = 22000 }
            };

            // Filter people with salary > 25000 and designation post = "Project Manager"
            var filteredPeople = people
                .Where(p => p.Salary > 25000 && p.DesignationPost.Equals("Project Manager", StringComparison.OrdinalIgnoreCase))
                .ToList();

            // Display the filtered list
            Console.WriteLine("Filtered People (Salary > 25000 and Designation = Project Manager):\n");
            foreach (var person in filteredPeople)
            {
                Console.WriteLine($"Name: {person.Name}, Age: {person.Age}, Designation: {person.DesignationPost}, Salary: {person.Salary}");
            }

            // Prevent console from closing immediately
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
