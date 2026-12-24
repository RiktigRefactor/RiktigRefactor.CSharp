using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var functions = new List<Func<int>>();
        {
            var number = 1;
            functions.Add(() => number);
        }
        {
            var number = 2;
            functions.Add(() => number);
        }

        if (functions[0]() != 1 || functions[1]() != 2)
        {
            throw new Exception("wrong numbers");
        }
    }
}
