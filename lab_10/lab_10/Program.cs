using System;
using System.Collections.Generic;

public class FindDuplicates
{
    public static void Main(string[] args)
    {
        int[] arr = { 4, 7, 7, 0, 1, 4, 1 }; // Array with repeated numbers
        Console.WriteLine("Duplicate values in the array:");

        // Use a HashSet to store identified duplicates to avoid re-printing them
        HashSet<int> identifiedDuplicates = new HashSet<int>();

        // Outer loop to pick each element
        for (int i = 0; i < arr.Length; i++)
        {
            // Inner loop to compare the current element with the rest
            // Start j from i + 1 to avoid comparing an element with itself
            // and to avoid finding the same pair twice (e.g., arr[0]==arr[3] and arr[3]==arr[0])
            for (int j = i + 1; j < arr.Length; j++)
            {
                // If a duplicate is found
                if (arr[i] == arr[j])
                {
                    // Check if this duplicate has already been identified and printed
                    if (!identifiedDuplicates.Contains(arr[i]))
                    {
                        Console.WriteLine(arr[i]);
                        identifiedDuplicates.Add(arr[i]); // Add to set of identified duplicates
                    }
                    // No need to continue inner loop for this 'i' once a duplicate for arr[i] is found
                    // since we only care about printing each unique duplicate value once.
                    // If you want to print all instances of duplicates, remove the break;
                    break;
                }
            }
        }
    }
}

