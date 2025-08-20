using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace list
{
    class Program
    {
        static void Main()
        {
            // Create a list of numbers
            List<int> numbers = Enumerable.Range(1, 50).ToList();

            // Filter numbers divisible by 3
            var divisibleBy3 = numbers.Where(n => n % 3 == 0);

            // Print the numbers divisible by 3
            Console.WriteLine("Numbers divisible by 3:");
            foreach (int num in divisibleBy3)
            {
                Console.Write(num + " ");
            }
        }
    }
}
