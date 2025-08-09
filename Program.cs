using System;
using System.Collections.Generic;

namespace Even_or_Odd_Organizer;

public static class Program
{
    public static void Main()
    {
        List<int> numbers = new List<int>();
        List<int> evenList = new List<int>();
        List<int> oddList = new List<int>();

        Console.WriteLine("Enter 12 numbers:");

        for (int i = 1; i <= 12; i++)
        {
            // Ask the user to enter 12 numbers
            Console.Write($"Number {i}: ");
            int num = int.Parse(Console.ReadLine());
            numbers.Add(num);

            // if the number is even add to evenLisy
            if (num % 2 == 0)
                evenList.Add(num);
            else // add to oddList
                oddList.Add(num);
        }

        // Print all numbers
        Console.WriteLine("\nOriginal List:");
        Console.WriteLine(string.Join(", ", numbers));

        //Print Even numbers
        Console.WriteLine("\nEven Numbers:");
        Console.WriteLine(string.Join(", ", evenList));

        // Print Odd numbers
        Console.WriteLine("\nOdd Numbers:");
        Console.WriteLine(string.Join(", ", oddList));
    }
}


    }
}
