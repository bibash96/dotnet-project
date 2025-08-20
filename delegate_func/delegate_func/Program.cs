using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace delegate_func
{
    class Program
    {
        static void Main(string[] args)
        {
            // Define a Func delegate that takes an int and returns a bool
            Func<int, bool> isDivisibleBy3 = num => num % 3 == 0;

            // Print numbers divisible by 3 from 1 to 30
            Console.WriteLine("Numbers divisible by 3 between 1 and 26:");
            for (int i = 1; i <= 26; i++)
            {
                if (isDivisibleBy3(i))
                {
                    Console.Write(i + " ");
                }
            }
            Console.WriteLine();
        }
    }
}
