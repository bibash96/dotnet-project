using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace io_exception
{
    class Program
    {
        static void Main()
        {
            try
            {
                Console.WriteLine("Numbers between 1 and 50 divisible by 3:");
                for (int i = 1; i <= 50; i++)
                {
                    if (i % 3 == 0)
                    {
                        Console.WriteLine(i);
                    }
                    else
                    {
                        // Throw IOException for numbers not divisible by 3 (just for illustration)
                        throw new IOException($"Number {i} is not divisible by 3");
                    }
                }
            }
            catch (IOException ex)
            {
                // Handle IOException here (just print the message)
                Console.WriteLine($"IO Exception caught: {ex.Message}");
            }
        }
    }
}
