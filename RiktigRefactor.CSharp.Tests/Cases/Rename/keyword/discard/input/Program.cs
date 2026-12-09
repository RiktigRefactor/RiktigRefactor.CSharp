using System;

class /*|*/Cat
{
}

class Program
{
    static void Main()
    {
        object animal = 5;
        var result = "";
        try
        {
            result = animal switch { string => "text", Cat => "cat" };
        }
        catch (InvalidOperationException)
        {
            result = "neither";
        }

        Console.WriteLine(result);
        if (result != "neither")
            throw new Exception("The switch must not match an int, got " + result);
    }
}
