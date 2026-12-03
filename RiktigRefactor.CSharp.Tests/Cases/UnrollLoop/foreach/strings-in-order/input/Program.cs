using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var log = "";
        /*|*/foreach (var name in new[] { "a", "b", "c" })
        {
            log += name + ";";
        }

        if (log != "a;b;c;")
        {
            throw new Exception($"Expected \"a;b;c;\".");
        }
    }
}
