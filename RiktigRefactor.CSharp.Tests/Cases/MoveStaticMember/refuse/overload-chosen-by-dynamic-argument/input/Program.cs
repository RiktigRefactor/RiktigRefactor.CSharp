using System;

class Source
{
    public static string Describe(object value) => "object";

    public static string /*|*/Describe(string value) => "string";
}

class Target
{
}

class Program
{
    static void Main()
    {
        foreach (dynamic value in new object[] { "text", 5 })
        {
            Console.WriteLine(Source.Describe(value));
        }

        Console.WriteLine(Source.Describe("text"));
    }
}
