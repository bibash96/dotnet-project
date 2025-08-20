using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace iNvalid_cast
{
    class Program
    {
        static void Main()
        {
            object[] items = { 6, 9, "hehehe", 15, 25, 30, 42, "hahaha" };

            Console.WriteLine("Numbers divisible by 3:");

            foreach (object item in items)
            {
                try
                {
                    // 🔹 Forcefully cast object to int
                    int num = (int)item;

                    if (num % 3 == 0)
                    {
                        Console.WriteLine(num);
                    }
                }
                catch (InvalidCastException ex)
                {
                    // Handle when casting fails
                    Console.WriteLine($"InvalidCastException: '{item}' is not an integer.");
                }
            }
        }
    }
}
