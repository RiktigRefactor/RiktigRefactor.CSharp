using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var functions = new List<Func<int>>();
        /*|*/foreach (var number in new[] { 1, 2 })
        {
            functions.Add(() => 42);
        }

        if (!ReferenceEquals(functions[0], functions[1]))
        {
            throw new Exception("the delegates are different");
        }
    }
}
