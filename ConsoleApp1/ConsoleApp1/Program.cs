using System;

class Program
{
    static void Main()
    {
        int[] numbers = new int[10];
        Random random = new Random();
        int countGreaterThan50 = 0;

        // Fill the array with random numbers between 1 and 100
        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] = random.Next(1, 200); // upper bound is exclusive
        }

        // Count how many are greater than 50
        for (int i = 0; i < numbers.Length; i++)
        {
            if (numbers[i] > 50)
            {
                countGreaterThan50++;
            }
        }

        // Output the array and the count
        Console.WriteLine("Numbers: " + string.Join(", ", numbers));
        Console.WriteLine("Count of numbers greater than 50: " + countGreaterThan50);
    }
}
