using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace @delegate
{
    // Define a delegate that accepts an int and returns a bool
    delegate bool CheckDivisible(int number);

    class Program
    {
        static void Main(string[] args)
        {
            // Declare the delegate instance and assign a method/lambda
            CheckDivisible isDivisibleBy3 = n => n % 3 == 0;

            Console.WriteLine("Numbers divisible by 3 between 1 and 10:");

            for (int i = 1; i <= 10; i++)
            {
                // Use the delegate to check divisibility
                if (isDivisibleBy3(i))
                {
                    Console.Write(i + " ");
                }
            }

            Console.WriteLine();
        }
    }
}
