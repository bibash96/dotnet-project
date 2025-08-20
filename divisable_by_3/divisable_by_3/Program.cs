using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter the start number:");
        int start = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter the end number:");
        int end = int.Parse(Console.ReadLine());

        Console.WriteLine($"Numbers divisible by 3 between {start} and {end}:");
        for (int i = start; i <= end; i++)
        {
            if (i % 3 == 0)
            {
                Console.WriteLine(i);
            }
        }
    }
}
