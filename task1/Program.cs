using System;

namespace task1
{
     class Program
    {
        static void Main(string[] args)
        {
            // Create instance of Operators class
            Operators op = new Operators();

            // Call arithmetic methods
            op.Add(10, 5);
            op.Subtract(10, 5);
            op.Multiply(10, 5);
            op.Divide(10, 5);
            op.Divide(10, 0); // Test division by zero

            // Call OddEvenFinder
            op.OddEvenFinder(10);
            op.OddEvenFinder(7);

        }
    }
}
