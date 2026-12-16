using System;

class Program
{
    static string Describe((int low, int high) range) => "named";

    static string Describe(ValueTuple<int, long> range) => "long";

    static void Main()
    {
        int bound = 1;
        var described = Describe(/*[*/(bound, bound)/*]*/);
        Console.WriteLine(described);
        if (described != "named")
            throw new Exception("another overload was chosen: " + described);
    }
}
