using System;

namespace task2
{
    public class NullOperations
    {
        public void PerformNullChecks()
        {
            string username = null;

            // Null check using ternary operator
            string message = (username == null) ? "Username is not available" : username;
            Console.WriteLine("Ternary Operator: " + message);

            // Null check using null-coalescing operator
            Console.WriteLine("Null-Coalescing Operator: " + (username ?? "Username is not available"));

            // Null-coalescing assignment operator
            username ??= "DefaultUser";
            Console.WriteLine("After Null-Coalescing Assignment: " + username);
        }
    }
}
