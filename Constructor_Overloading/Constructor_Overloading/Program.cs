using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Constructor_Overloading
{
    using System;

    class DivisibleBy3
    {
        private int limit;

        // Default constructor (prints numbers up to 30)
        public DivisibleBy3()
        {
            limit = 20;
            PrintNumbers(limit);
        }

        // Parameterized constructor (prints numbers up to given limit)
        public DivisibleBy3(int n)
        {
            limit = n;
            PrintNumbers(limit);
        }

        private void PrintNumbers(int n)
        {
            Console.WriteLine($"Numbers divisible by 3 up to {n}:");
            for (int i = 0; i <= n; i++)
            {
                if (i % 3 == 0)
                {
                    Console.Write(i + " ");
                }
            }
            Console.WriteLine();
        }
    }

    class Program
    {
        static void Main()
        {
            // Using default constructor
            DivisibleBy3 defaultDivisible = new DivisibleBy3();

            // Using parameterized constructor to specify the limit
            DivisibleBy3 customDivisible = new DivisibleBy3(60);
        }
    }

}
