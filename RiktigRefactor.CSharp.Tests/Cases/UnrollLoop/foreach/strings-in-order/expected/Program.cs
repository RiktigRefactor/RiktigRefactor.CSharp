using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var log = "";
        {
            var name = "a";
            log += name + ";";
        }
        {
            var name = "b";
            log += name + ";";
        }
        {
            var name = "c";
            log += name + ";";
        }

        if (log != "a;b;c;")
        {
            throw new Exception($"Expected \"a;b;c;\".");
        }
    }
}
