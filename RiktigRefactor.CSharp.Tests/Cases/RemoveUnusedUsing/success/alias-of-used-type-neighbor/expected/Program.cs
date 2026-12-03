using System;
using Numbers = System.Collections.Generic.List<int>;

class Program
{
    static void Main()
    {
        var numbers = new Numbers { 4, 5 };
        if (numbers.Count != 2)
        {
            throw new Exception("Expected 2.");
        }
    }
}
