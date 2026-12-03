using System;
using System.Collections.Generic;

class Program
{
    static int Calls;

    static List<int> Items()
    {
        Calls++;
        return [1, 2, 3];
    }

    static void Main()
    {
        string text;
        var items = Items();
        text = items.Count.ToString();
        if (text != "3" || Calls != 1)
        {
            throw new Exception("Expected 3 from one call.");
        }
    }
}
