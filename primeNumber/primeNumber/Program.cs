using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 1,2,3,4, 5,6,7,8,9,10,11,12, 13,};

        foreach (int num in numbers)
        {
            if (IsPrime(num))
                Console.WriteLine($"{num} is a prime number.");
            else
                Console.WriteLine($"{num} is NOT a prime number.");
        }
    }

    static bool IsPrime(int number)
    {
        if (number <= 1)
            return false;

        for (int i = 2; i <= Math.Sqrt(number); i++)
        {
            if (number % i == 0)
                return false;
        }

        return true;
    }
}
