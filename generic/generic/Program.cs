using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace generic
{
    class Program
    {
        // Generic method to print numbers divisible by 3
        static void PrintDivisibleBy3<T>(List<T> numbers) where T : IConvertible
        {
            foreach (var number in numbers)
            {
                // Convert generic type to int for divisibility check
                int value = Convert.ToInt32(number);

                if (value % 3 == 0)
                {
                    Console.WriteLine(value);
                }
            }
        }

        static void Main()
        {
            List<int> intNumbers = new List<int> { 5, 1, 3, 7, 6, 14, 15 };
            List<double> doubleNumbers = new List<double> { 3.33, 2.0, 15.25, 8.0, 2.0 };

            Console.WriteLine("Integers divisible by 3:");
            PrintDivisibleBy3(intNumbers);

            Console.WriteLine("\nDoubles divisible by 3:");
            PrintDivisibleBy3(doubleNumbers);

            Console.ReadKey();
        }
    }
}
