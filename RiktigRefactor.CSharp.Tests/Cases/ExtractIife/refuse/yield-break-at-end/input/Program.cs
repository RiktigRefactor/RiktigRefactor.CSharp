using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static IEnumerable<int> Numbers(bool stop)
    {
        yield return 1;
        /*[*/if (stop)
        {
            yield break;
        }

        Console.Out.Flush();/*]*/
    }

    static void Main()
    {
        if (Numbers(true).Count() != 1)
        {
            throw new Exception("There should be one number.");
        }
    }
}
