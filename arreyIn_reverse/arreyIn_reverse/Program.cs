using System;

class Program
{
    static void Main()
    {
        int[] arr = new int[10];  // Declare an array to store 10 integers

        // Store values in the array through user input
        for (int i = 0; i < 10; i++)
        {
            Console.Write($"Enter value for element {i + 1}: ");
            arr[i] = Convert.ToInt32(Console.ReadLine());
        }

        Console.WriteLine("\nValues in reverse order:");

        // Print the array values in reverse order using a for loop
        for (int i = 9; i >= 0; i--)
        {
            Console.WriteLine(arr[i]);
        }
    }
}
