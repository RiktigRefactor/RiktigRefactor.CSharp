using System;

class Source
{
    string Describe(int number) => "int";

    public string Describe(object value) => "object";

    public static string /*|*/Get(Source source) => source.Describe(1);
}

class Target
{
}

class Other
{
    public static string Probe()
    {
        dynamic source = new Source();
        return source.Describe(1);
    }
}

class Program
{
    static void Main()
    {
        var bound = Source.Get(new Source());
        var dynamicBound = Other.Probe();
        Console.WriteLine(bound);
        Console.WriteLine(dynamicBound);
        if (bound != "int" || dynamicBound != "object")
            throw new Exception("Overloads must bind as before: " + bound + ", " + dynamicBound);
    }
}
