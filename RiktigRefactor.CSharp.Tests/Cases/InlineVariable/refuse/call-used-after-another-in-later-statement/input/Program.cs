using System;

class Program
{
    static string trace = "";

    static int Mark(string label)
    {
        trace += label;
        return 1;
    }

    static void Main()
    {
        var /*|*/first = Mark("A");
        Mark("B");
        var sum = Mark("C") + first;
        if (sum != 2 || trace != "ABC")
        {
            throw new Exception("trace " + trace);
        }
    }
}
