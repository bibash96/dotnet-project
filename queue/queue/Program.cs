using System;
 using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace queue
{
    class Program
    {
        static void Main()
        {
            Queue<int> numbers = new Queue<int>();

            // Enqueue numbers from 1 to 20
            for (int i = 1; i <= 20; i++)
            {
                numbers.Enqueue(i);
            }

            Console.WriteLine("Numbers divisible by 3:");

            while (numbers.Count > 0)
            {
                int num = numbers.Dequeue();
                if (num % 3 == 0)
                {
                    Console.WriteLine(num);
                }
            }
        }
    }
}
