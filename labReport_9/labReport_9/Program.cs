using System;

class Program
{
    // Declare a function pointer named 'pointer' accepting two ints and returning an int
    static unsafe delegate*<int, int, int> pointer;

    static unsafe void Main()
    {
        // Assign the function pointer to point to the Add method
        pointer = &Add;

        // Call the function through the pointer with two arguments
        int result = pointer(10, 20);

        // Read and print the value set inside the function (sum of arguments)
        Console.WriteLine($"Result from function pointer call: {result}");
    }

    // Example function that takes two ints and returns their sum
    static int Add(int x, int y)
    {
        return x + y;
    }
}
