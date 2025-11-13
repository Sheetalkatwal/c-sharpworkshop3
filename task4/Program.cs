namespace task4;

class Program
{
    static void Main(string[] args)
    {
        // Console.WriteLine("Hello, World!");
        UsingSwitch us = new UsingSwitch();
        try
        {
            Console.WriteLine("eNTER THE DAY OF WEEK");
            int number = Int32.Parse(Console.ReadLine());
           Console.WriteLine(us.dayofweek(number));

        }
        catch(FormatException ex)
        {
            Console.WriteLine("Please enter the inumber");
            
        }
    }
}