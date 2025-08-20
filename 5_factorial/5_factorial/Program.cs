using System;

class Program
{
    static void Main()
    {
        int number = 5;
        int result = Factorial(number);
        Console.WriteLine($"Factorial of {number}! is {result}");
    }

    // Recursive method to calculate factorial
    static int Factorial(int n)
    {
        if (n == 0) // Base case: factorial of 0 is 1
            return 1;
        else
            return n * Factorial(n - 1); // Recursive call
    }
}
