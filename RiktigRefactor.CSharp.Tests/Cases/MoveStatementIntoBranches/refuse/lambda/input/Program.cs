using System;
using System.Collections.Generic;

class Program
{
    static int Run()
    {
        var actions = new HashSet<Action>();
        for (var round = 0; round < 2; round++)
        {
            string text;
            if (round == 0)
            {
                text = "a";
            }
            else
            {
                text = "b";
            }

            /*|*/actions.Add(() => { });
        }

        return actions.Count;
    }

    static void Main()
    {
        Check(Run().ToString(), "1");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
