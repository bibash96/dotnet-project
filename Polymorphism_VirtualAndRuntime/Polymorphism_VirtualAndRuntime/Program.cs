using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism_VirtualAndRuntime
{
    class NumberPrinter
    {
        // 🔹 Virtual method
        public virtual void PrintDivisibleByThree(int[] numbers)
        {
            Console.WriteLine("Base class: Numbers divisible by 3 are:");
            foreach (int num in numbers)
            {
                if (num % 3 == 0)
                    Console.Write(num + " ");
            }
            Console.WriteLine();
        }
    }

    class CustomPrinter : NumberPrinter
    {
        // 🔹 Overriding method → Runtime polymorphism
        public override void PrintDivisibleByThree(int[] numbers)
        {
            Console.WriteLine("Derived class (runtime polymorphism): Numbers divisible by 3 are:");
            foreach (int num in numbers)
            {
                if (num % 3 == 0)
                    Console.Write("[" + num + "] ");  // different style
            }
            Console.WriteLine();
        }
    }

    class Program
    {
        static void Main()
        {
            int[] nums = { 8, 9, 15, 16, 7, 23, 22 };

            // 🔹 Base class reference
            NumberPrinter basePrinter = new NumberPrinter();
            basePrinter.PrintDivisibleByThree(nums);  // Calls base version

            // 🔹 Runtime polymorphism
            NumberPrinter polyPrinter = new CustomPrinter();
            polyPrinter.PrintDivisibleByThree(nums);  // Calls derived version at runtime
        }
    }
}
