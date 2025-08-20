using System;

class Program
{
    static void Main()
    {
        int[] numbers = new int[10];
        Console.WriteLine("Enter 10 numbers:");

        for (int i = 0; i < 10; i++)
        {
            numbers[i] = Convert.ToInt32(Console.ReadLine());
        }

        // Initialize max and min with the first element
        int max = numbers[0];
        int min = numbers[0];

        for (int i = 1; i < 10; i++)
        {
            if (numbers[i] > max)
                max = numbers[i];
            if (numbers[i] < min)
                min = numbers[i];
        }

        int difference = max - min;

        Console.WriteLine($"Maximum value: {max}");
        Console.WriteLine($"Minimum value: {min}");
        Console.WriteLine($"Difference (max - min): {difference}");
    }
}
