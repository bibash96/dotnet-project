using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace arrayTypeMismatch_excepetion
{
    class Program
    {
        static void Main()
        {
            try
            {
                // 🔹 Create an array of integers
                int[] numbers = { 5, 9, 12, 14, 18, 20, 21 };

                Console.WriteLine("Numbers divisible by 3:");
                foreach (int num in numbers)
                {
                    if (num % 3 == 0)
                        Console.Write(num + " ");
                }
                Console.WriteLine();

                // 🔹 Demonstrating ArrayTypeMismatchException
                Console.WriteLine("\nTrying to insert wrong type into array...");

                object[] objArray = new string[5]; // actually a string[] array
                objArray[0] = "Hello";             // OK
                objArray[1] = 123;                 // ❌ Wrong type → ArrayTypeMismatchException
            }
            catch (ArrayTypeMismatchException ex)
            {
                Console.WriteLine("\nException Caught: " + ex.GetType().Name);
                Console.WriteLine("Message: " + ex.Message);
            }
        }
    }
}
