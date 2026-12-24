using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var functions = new List<Func<int>>();
        /*|*/foreach (var number in new[] { 1, 2 })
        {
            functions.Add(() => number);
        }

        if (functions[0]() != 1 || functions[1]() != 2)
        {
            throw new Exception("wrong numbers");
        }
    }
}
