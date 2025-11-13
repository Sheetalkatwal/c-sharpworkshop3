namespace task3;

// using IfSwitch;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("enter the age");
        String age = Console.ReadLine();
        try
        {
        int ageToNumber = Int32.Parse(age);
            IfandSwitch fa = new IfandSwitch();
            Console.WriteLine(fa.usingif(ageToNumber));

        }
        catch(System.FormatException e)
        {
            Console.WriteLine("pLEASE input the integer");
            
        }




    }
}