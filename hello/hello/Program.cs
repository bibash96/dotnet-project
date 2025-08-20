using System;

class Program
{
    static void Main()
    {
        // Initialize an array with 10 integers
        int[] numbers = new int[10] { 3, 8, 12, 5, 7, 14, 21, 6, 9, 10 };

        // Use a for loop to iterate through the array
        for (int i = 0; i < numbers.Length; i++)
        {
            // Check if the number is even or odd
            if (numbers[i] % 2 == 0)
            {
                Console.WriteLine($"{numbers[i]} is even.");
            }
            else
            {
                Console.WriteLine($"{numbers[i]} is odd.");
            }
        }
    }
}