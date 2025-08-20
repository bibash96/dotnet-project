using System;

class Program
{
    static void Main()
    {
        int[] numbers = new int[10];

        Console.WriteLine("Enter 10 integers (can include negatives):");
        for (int i = 0; i < 10; i++)
        {
            // Read and parse input
            numbers[i] = int.Parse(Console.ReadLine());
        }

        // Replace negative numbers with 0
        for (int i = 0; i < 10; i++)
        {
            if (numbers[i] < 0)
            {
                numbers[i] = 0;
            }
        }

        // Print the updated array
        Console.WriteLine("Updated array:");
        foreach (int num in numbers)
        {
            Console.Write(num + " ");
        }
    }
}
