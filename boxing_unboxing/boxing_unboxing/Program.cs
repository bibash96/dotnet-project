using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace boxing_unboxing
{
    using System;

    class Program
    {
        static void Main()
        {
            for (int i = 1; i <= 10; i++)
            {
                if (i % 3 == 0)
                {
                    // Boxing: converting value type int to object
                    object boxedNumber = i;

                    // Unboxing: converting object back to int
                    int unboxedNumber = (int)boxedNumber;

                    Console.WriteLine(unboxedNumber);
                }
            }
        }
    }

}
