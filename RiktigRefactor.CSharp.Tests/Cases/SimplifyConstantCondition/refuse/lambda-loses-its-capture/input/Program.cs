using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var actions = new List<Action>();
        for (var round = 0; round < 2; round++)
        {
            var count = round;
            actions.Add(() =>
            {
                /*|*/if (false)
                {
                    count++;
                }

                Console.Write("");
            });
        }

        Check(actions[0] == actions[1], false);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
