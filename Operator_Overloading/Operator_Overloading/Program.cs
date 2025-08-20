using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operator_Overloading
{
    class Number
    {
        public int Value { get; set; }

        public Number(int value)
        {
            Value = value;
        }

        // Overload the % operator to check divisibility by an integer
        public static bool operator %(Number n, int divisor)
        {
            return n.Value % divisor == 0;
        }
    }

    class Program
    {
        static void Main()
        {
            // Print numbers divisible by 3 from 1 to 30
            for (int i = 1; i <= 20; i++)
            {
                Number num = new Number(i);
                if (num % 3)
                {
                    Console.WriteLine(i + " is divisible by 3");
                }
            }
        }
    }
}
