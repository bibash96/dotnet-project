using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstraction__aBstract_sEaled
{
    using System;

    // Abstract class defines the abstraction
    abstract class NumberChecker
    {
        // Abstract method to check if a number meets condition
        public abstract bool IsDivisibleByThree(int number);

        // Concrete method to print numbers divisible by 3 in a range
        public void PrintDivisibleNumbers(int start, int end)
        {
            for (int i = start; i <= end; i++)
            {
                if (IsDivisibleByThree(i))
                {
                    Console.WriteLine(i);
                }
            }
        }
    }

    // Sealed class inherits the abstract class and implements the abstract method
    sealed class DivisibleByThreeChecker : NumberChecker
    {
        public override bool IsDivisibleByThree(int number)
        {
            return number % 3 == 0;
        }
    }

    class Program
    {
        static void Main()
        {
            NumberChecker checker = new DivisibleByThreeChecker();
            Console.WriteLine("Numbers divisible by 3 between 1 and 25:");
            checker.PrintDivisibleNumbers(1, 25);
        }
    }

}
