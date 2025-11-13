namespace task5;

using System;

public class LoopOperations
{
    public void CalculateSumUsingForLoop(int n)
    {
        int sum = 0;
        for (int i = 0; i <= n; i++)
        {
            sum += i;
        }
        Console.WriteLine($"The sum of numbers from 0 to {n} is {sum}");
    }

    public void PrintNumbersUsingWhileLoop(int n)
    {
        int i = 1;
        while (i <= n)
        {
            if (i % 4 == 0)
            {
                i++; // Prevent infinite loop after 'continue'
                continue;
            }

            if (i == 15)
            {
                break;
            }

            Console.WriteLine(i);
            i++;
        }
    }

    public int CalculateArraySum(int[] numbers)
    {
        int sum = 0;
        foreach (int num in numbers)
        {
            sum += num;
        }
        return sum;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Loop Operations Demo ===\n");

        LoopOperations loopOps = new LoopOperations();

        // For loop example
        loopOps.CalculateSumUsingForLoop(10);

        // While loop example
        Console.WriteLine("\nPrinting numbers using while loop:");
        loopOps.PrintNumbersUsingWhileLoop(20);

        // Array sum example
        int[] sampleArray = { 2, 4, 6, 8, 10 };
        int total = loopOps.CalculateArraySum(sampleArray);
        Console.WriteLine($"\nThe sum of array elements is {total}");
    }
}
