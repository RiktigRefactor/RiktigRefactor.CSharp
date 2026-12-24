using System;

class Program
{
    static string Describe(object value) => value.ToString()!;

    static void Main()
    {
        object value = 5;
        var text = value.ToString()!;
        if (text != "5")
        {
            throw new Exception("Expected 5.");
        }
    }
}
