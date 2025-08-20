using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dictionary
{
    class Program
    {
        static void Main()
        {
            // Create a dictionary with number as key and some value (e.g., square of number)
            Dictionary<int, int> numbers = new Dictionary<int, int>();

            // Add numbers from 1 to 20 with their squares as values
            for (int i = 1; i <= 25; i++)
            {
                numbers.Add(i, i * i);
            }

            Console.WriteLine("Numbers divisible by 3:");

            // Iterate and print numbers divisible by 3
            foreach (var kvp in numbers)
            {
                if (kvp.Key % 3 == 0)
                {
                    Console.WriteLine(kvp.Key);
                }
            }
        }
    }
}
