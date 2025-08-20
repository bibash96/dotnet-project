using System;
using System.Collections.Generic;

using System.Linq;

public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
}


class Program
{
    static void Main()
    {
        // Create a list of people
        var people = new List<Person>
        {
            new Person { Name = "ram", Age = 25 },
            new Person { Name = "gita", Age = 30 },
            new Person { Name = "sita", Age = 28 },
            new Person { Name = "deena", Age = 25 },
            new Person { Name = "enna", Age = 28 },
            new Person { Name = "meena", Age = 22 },
        };

        // Filter people whose name is "ram" or "gita"
        var filteredPeople = people
            .Where(p => p.Name.Equals("ram", StringComparison.OrdinalIgnoreCase) ||
                        p.Name.Equals("gita", StringComparison.OrdinalIgnoreCase))
            .ToList();

        // Display the filtered people
        Console.WriteLine("Filtered People:");
        foreach (var person in filteredPeople)
        {
            Console.WriteLine($"Name: {person.Name}, Age: {person.Age}");
        }
    }
}
