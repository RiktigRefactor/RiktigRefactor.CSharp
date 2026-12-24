using System;

class Program
{
    static void Main()
    {
        var /*|*/start = "a";
        var joined = start + "b";
        if (ReferenceEquals(joined, "ab"))
        {
            throw new Exception("the strings are one object");
        }
    }
}
