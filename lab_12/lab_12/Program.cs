using System;

class Program
{
    static void Main()
    {
        int[] numbers = new int[20];

        // Fill the array with numbers from 1 to 20
        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] = i + 1;
        }

        // Loop through the array and print fizz, buzz, or fizzbuzz
        foreach (int num in numbers)
        {
            if (num % 3 == 0 && num % 5 == 0)
            {
                Console.WriteLine("fizzbuzz");
            }
            else if (num % 3 == 0)
            {
                Console.WriteLine("fizz");
            }
            else if (num % 5 == 0)
            {
                Console.WriteLine("buzz");
            }
            else
            {
                Console.WriteLine(num);
            }
        }
    }
}
