using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        CheckContains(1);
        CheckContains(2);
    }

    static void CheckContains(dynamic number)
    {
        if (!/*[*/new HashSet<int> { number }/*]*/.Contains((int)number))
        {
            throw new Exception("The set has the number.");
        }
    }
}
