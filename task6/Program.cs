namespace task6;

using System;

public class FormatHelper
{
    public string ValidatePasswordStrength(string password)
    {
        if (password.Length < 6)
        {
            throw new FormatException("Password must be at least 6 characters long.");
        }
        return "Password satisfies the requirement.";
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Format Validation Program ===\n");

        // Number validation
        try
        {
            Console.Write("Please enter a number: ");
            int number = int.Parse(Console.ReadLine());
            Console.WriteLine($"You entered: {number}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid input! Please enter a valid integer number.");
        }
        finally
        {
            Console.WriteLine("Number input block executed.\n");
        }

        // Password validation
        FormatHelper formatHelper = new FormatHelper();

        try
        {
            Console.Write("Please enter your password: ");
            string password = Console.ReadLine();
            string result = formatHelper.ValidatePasswordStrength(password);
            Console.WriteLine(result);
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Password validation block executed.");
        }

        Console.WriteLine("\n=== Program Completed Successfully ===");
    }
}
