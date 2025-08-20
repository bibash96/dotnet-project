using System;

public class NumberComparison
{
    public static void Main(string[] args)
    {
        // Declare variables to store the two integers
        int number1;
        int number2;

        Console.WriteLine("Welcome to the Integer Comparison Program!");

        // Read the first integer from the user
        Console.Write("Please enter the first integer: ");
        string input1 = Console.ReadLine();

        // Attempt to parse the input string to an integer
        // Use int.TryParse for safer conversion, which returns false if conversion fails
        if (int.TryParse(input1, out number1))
        {
            // Read the second integer from the user
            Console.Write("Please enter the second integer: ");
            string input2 = Console.ReadLine();

            if (int.TryParse(input2, out number2))
            {
                // Compare the two numbers and print the result
                if (number1 > number2)
                {
                    Console.WriteLine($"\nResult: The first number ({number1}) is greater than the second number ({number2}).");
                }
                else if (number2 > number1)
                {
                    Console.WriteLine($"\nResult: The second number ({number2}) is greater than the first number ({number1}).");
                }
                else // numbers are equal
                {
                    Console.WriteLine($"\nResult: Both numbers are equal ({number1}).");
                }
            }
            else
            {
                Console.WriteLine("Invalid input for the second number. Please enter a valid integer.");
            }
        }
        else
        {
            Console.WriteLine("Invalid input for the first number. Please enter a valid integer.");
        }

        Console.WriteLine("\nPress any key to exit.");
        Console.ReadKey(); // Keep the console window open until a key is pressed
    }
}
