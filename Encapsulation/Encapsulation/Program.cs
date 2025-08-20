using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation
{
    class NumberChecker
    {
        // Private fields to store range limits
        private int start;
        private int end;

        // Public properties to set/get the range with encapsulation
        public int Start
        {
            get { return start; }
            set { start = value; }
        }

        public int End
        {
            get { return end; }
            set { end = value; }
        }

        // Method to print numbers divisible by 3 in the range
        public void PrintDivisibleByThree()
        {
            Console.WriteLine($"Numbers divisible by 3 between {start} and {end}:");
            for (int i = start; i <= end; i++)
            {
                if (i % 3 == 0)
                {
                    Console.Write(i + " ");
                }
            }
            Console.WriteLine();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            NumberChecker nc = new NumberChecker();

            // Setting the range via encapsulated properties
            nc.Start = 1;
            nc.End = 15;

            nc.PrintDivisibleByThree();

            Console.ReadKey();
        }
    }
}

