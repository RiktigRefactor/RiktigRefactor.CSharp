using System;
using System.Linq;

class Program
{
    static void Main()
    {
        var /*|*/limit = 2;
        var numbers = new[] { 1, 2, 3 };
        var big = from number in numbers where number > limit select number;
        if (big.Count() != 1)
        {
            throw new Exception("count");
        }
    }
}
