using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var functions = new HashSet<Func<int>>();
        /*|*/foreach (var number in new[] { 1, 2 })
        {
            static int Answer() => 42;
            functions.Add(Answer);
        }

        if (functions.Count != 1)
        {
            throw new Exception("functions " + functions.Count);
        }
    }
}
