using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stack
{
    class Program
    {
        static void Main()
        {
            Stack<int> numbers = new Stack<int>();

            // Push numbers from 1 to 40 onto stack
            for (int i = 1; i <= 40; i++)
            {
                numbers.Push(i);
            }

            Console.WriteLine("Numbers divisible by 3:");

            while (numbers.Count > 0)
            {
                int num = numbers.Pop();
                if (num % 3 == 0)
                {
                    Console.WriteLine(num);
                }
            }
        }
    }
}
