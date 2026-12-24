using System;

class Program
{
    static string Describe(object value) => value.ToString()!;

    static void Main()
    {
        var text = /*|*/Describe(5);
        if (text != "5")
        {
            throw new Exception("Expected 5.");
        }
    }
}
