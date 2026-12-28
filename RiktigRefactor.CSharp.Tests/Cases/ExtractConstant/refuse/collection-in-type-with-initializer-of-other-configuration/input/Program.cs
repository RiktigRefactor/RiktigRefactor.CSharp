using System;

class Program
{
#if OTHER
    static readonly string Greeting = Greet();

    static string Greet()
    {
        Console.WriteLine("Hello");
        return "Hello";
    }
#endif

    static void Main()
    {
        if (/*[*/new[] { 2, 4, 8 }/*]*/[1] != 4)
        {
            throw new Exception("The second is 4.");
        }
    }
}
