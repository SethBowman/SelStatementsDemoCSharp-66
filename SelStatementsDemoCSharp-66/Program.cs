namespace SelStatementsDemoCSharp_66;

class Program
{
    static void Main(string[] args)
    {
        //if else statement

        int x = 7;
        int y = 16;
        
        if (x == y)
        {
            Console.WriteLine("Numbers are the same.");
        }
        else if (x > y)
        {
            Console.WriteLine($"{x} is greater than {y}.");
        }
        else
        {
            Console.WriteLine($"{x} is less than {y}.");
        }

        Console.WriteLine("Continue on..");
        
        //switch case statement

        string today = "HelLo";
        
        switch (today.ToLower())
        {
            case "monday":
            case "mon":
                Console.WriteLine("Today is Monday!");
                break;
            case "tuesday":
                Console.WriteLine("Today is Tuesday!");
                break;
            case "wednesday":
                Console.WriteLine("Today is Wednesday!");
                break;
            case "thursday":
                Console.WriteLine("Today is Thursday!");
                break;
            case "friday":
                Console.WriteLine("Today is Friday!");
                break;
            case "saturday":
                Console.WriteLine("Today is Saturday!");
                break;
            case "sunday":
                Console.WriteLine("Today is Sunday!");
                break;
            default:
                Console.WriteLine("That is not a valid day of the week.");
                break;
        }
    }
}