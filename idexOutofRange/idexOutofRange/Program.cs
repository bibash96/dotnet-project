using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace idexOutofRange
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Numbers divisible by 3 from 1 to 30:");
            for (int i = 1; i <= 30; i++)
            {
                if (i % 3 == 0)
                {
                    Console.Write(i + " ");
                }
            }
            Console.WriteLine();

            // Example to show IndexOutOfRangeException handling
            int[] arr = { 1, 2, 3, 4, 5 };

            try
            {
                // Intentionally access invalid index
                Console.WriteLine(arr[10]);
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine("Exception caught: " + ex.Message);
            }
        }
    }
}
