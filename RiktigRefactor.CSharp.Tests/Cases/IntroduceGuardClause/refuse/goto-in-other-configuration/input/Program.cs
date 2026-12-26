using System;
using System.Collections.Generic;

class Program
{
    static string Run()
    {
        var steps = new List<Func<int>>();
        var count = 0;
#pragma warning disable CS0164
    again:
        count++;
        /*|*/if (count < 3)
        {
            var step = count;
            steps.Add(() => step++);
        }
        else
        {
            return $"{steps[0]()} {steps[1]()}";
        }

#if OTHER
        goto again;
#else
        return "once";
#endif
    }

    static void Main()
    {
#if OTHER
        const string Expected = "1 2";
#else
        const string Expected = "once";
#endif
        var actual = Run();
        if (actual != Expected)
        {
            throw new Exception($"Expected {Expected} but got {actual}.");
        }
    }
}
