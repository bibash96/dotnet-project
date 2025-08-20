using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace generic_delegate
{
    // Generic delegate declaration
    public delegate bool CheckDivisible<T>(T number);

    class Program
    {
        static void Main(string[] args)
        {
            // Create instance of generic delegate with int type
            CheckDivisible<int> isDivisibleBy3 = IsDivisibleBy3;

            Console.WriteLine("Numbers divisible by 3 from 1 to 15:");

            for (int i = 1; i <= 15; i++)
            {
                if (isDivisibleBy3(i))
                {
                    Console.WriteLine(i);
                }
            }

            Console.ReadKey();
        }

        // Method matching delegate signature to check divisibility by 3
        public static bool IsDivisibleBy3(int num)
        {
            return num % 3 == 0;
        }
    }
}
