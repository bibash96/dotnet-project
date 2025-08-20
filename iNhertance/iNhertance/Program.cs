using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace iNhertance
{
    using System;

    namespace DivisibleBy3Example
    {
        // Base class for number operations
        class NumberOperations
        {
            public virtual void PrintDivisibleNumbers(int limit)
            {
                // This can be overridden in derived classes
            }
        }

        // Derived class that prints numbers divisible by 3
        class DivisibleBy3 : NumberOperations
        {
            public override void PrintDivisibleNumbers(int limit)
            {
                Console.WriteLine($"Numbers divisible by 3 up to {limit}:");
                for (int i = 1; i <= limit; i++)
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
                DivisibleBy3 divisibleBy3 = new DivisibleBy3();

                // Example: Print numbers divisible by 3 from 1 to 30
                divisibleBy3.PrintDivisibleNumbers(15);

                Console.ReadKey();
            }
        }
    }

}
