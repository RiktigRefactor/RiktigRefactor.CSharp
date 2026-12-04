using System;

class /*|*/Cat
{
}

class Program
{
    static void Main()
    {
        object animal = 5;
        try
        {
            Console.WriteLine(animal switch { string => "text", Cat => "cat" });
        }
        catch (InvalidOperationException)
        {
            Console.WriteLine("neither");
        }
    }
}
