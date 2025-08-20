using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lambda
{
    class Program
    {
        static void Main()
        {
            int[] numbers = { 5, 6, 10, 21, 12, 20, 25 };

            // 🔹 Using Lambda to filter divisible by 3
            var divisibleByThree = numbers.Where(n => n % 3 == 0);

            Console.WriteLine("Numbers divisible by 3:");
            foreach (var num in divisibleByThree)
            {
                Console.Write(num + " ");
            }
        }
    }
}
