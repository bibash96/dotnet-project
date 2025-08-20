using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dividedBy_zero
{
    class Program
    {
        static void Main()
        {
            int[] numbers = { 3, 7, 9, 10, 19, 21, 30 };

            Console.WriteLine("Numbers divisible by 3:");

            foreach (int num in numbers)
            {
                try
                {
                    // Here we purposely use division to check divisibility
                    if (num % 3 == 0)
                    {
                        int result = num / 3;
                        Console.WriteLine($"{num} is divisible by 3 (result: {result})");
                    }

                    // 🔹 Example of DivideByZeroException
                    if (num == 9) // Just to demonstrate
                    {
                        int error = num / 0; // This will throw DivideByZeroException
                    }
                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine("⚠️ Error: Division by zero occurred!");
                }
            }
        }
    }
}
