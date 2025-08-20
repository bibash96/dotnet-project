using System;

class Program
{
    static void Main()
    {
        // Create an array of 10 integers
        int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        // Initialize a variable to store the sum
        int sum = 0;

        // Use a for loop to calculate the sum of all elements
        for (int i = 0; i < numbers.Length; i++)
        {
            sum += numbers[i];
        }

        // Print the sum
        Console.WriteLine("The sum of all elements is: " + sum);
    }
}