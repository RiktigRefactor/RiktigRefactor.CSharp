using System;
using System.Collections.Generic;

class Program
{
    static int Run()
    {
        var actions = new HashSet<Action>();
        for (var round = 0; round < 3; round++)
        {
            if (round == 1)
            {
                continue;
            }
            else
            {
                actions.Add(Console.WriteLine);
            }

            /*|*/actions.Add(() => { });
        }

        return actions.Count;
    }

    static void Main()
    {
        Check(Run().ToString(), "2");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
