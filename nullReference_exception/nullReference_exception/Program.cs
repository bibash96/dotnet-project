using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nullReference_exception
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Intentional NullReferenceException demonstration
                string nullString = null;
                // This line will throw NullReferenceException because nullString is null
                Console.WriteLine(nullString.Length);
            }
            catch (NullReferenceException ex)
            {
                Console.WriteLine("Caught a NullReferenceException: " + ex.Message);
            }

            Console.WriteLine("\nNumbers divisible by 3 from 1 to 20:");

            for (int i = 1; i <= 20; i++)
            {
                if (i % 3 == 0)
                {
                    Console.WriteLine(i);
                }
            }
        }
    }
}

