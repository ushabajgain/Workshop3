namespace ConsoleApp3;

using System;

public class Task5
{
    public static void SumFrom1ToN()
    {
        Console.Write("Enter a number (N): ");
        int N = Convert.ToInt32(Console.ReadLine());
        int sum = 0;

        for (int i = 1; i <= N; i++)
        {
            sum += i;
        }

        Console.WriteLine($"Sum from 1 to {N} is: {sum}");
        Console.WriteLine(); // spacing
    }
    
    public static void PrintNumbersWithWhileLoop()
    {
        int i = 1;

        Console.WriteLine("Printing numbers from 1 to 20 (skip multiples of 4, stop at 15):");

        while (i <= 20)
        {
            if (i % 4 == 0)
            {
                i++;
                continue; 
            }

            if (i == 15)
            {
                break; 
            }

            Console.WriteLine(i);
            i++;
        }

        Console.WriteLine(); 
    }

    public static void SumArrayElements()
    {
        int[] numbers = { 3, 7, 2, 9, 5 };
        int sum = 0;

        foreach (int num in numbers)
        {
            sum += num;
        }

        Console.WriteLine("Array elements: " + string.Join(", ", numbers));
        Console.WriteLine("Sum of all elements = " + sum);
    }
}
