using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace address_in_ktm
{
    internal class Program
    {
        static void Main(string[] args)
        {// Create a list of tuples with name and address
            List<(string Name, string Address)> people = new List<(string, string)>
        {
            ("enna", "Kathmandu"),
            ("meena", "Lalitpur"),
            ("dika", "KTM, Bagmati"),
            ("daii", "Pokhara"),
            ("damaa", "ktm, Nepal"),
            ("rika", "brt, Nepal")
        };

            // Filter list to include only those with address containing 'ktm' (case insensitive)
            var filteredNames = people
                .Where(p => p.Address.IndexOf("ktm" , StringComparison.OrdinalIgnoreCase) >= 0)
                .Select(p => p.Name);

            // Join names into a comma separated string
            string result = string.Join(", ", filteredNames);

            // Output the result
            Console.WriteLine("Names with address in KTM: " + result);
        }
    }
}
    

