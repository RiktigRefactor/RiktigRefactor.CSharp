using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var readers = new HashSet<Func<int>>();
        /*|*/for (int i = 0; i < 3; i++)
        {
            readers.Add(() => i);
        }

        if (readers.Count != 1)
        {
            throw new Exception("readers " + readers.Count);
        }
    }
}
