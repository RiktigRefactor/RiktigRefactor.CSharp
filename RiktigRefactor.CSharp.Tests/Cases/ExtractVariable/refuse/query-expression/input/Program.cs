using System;
using System.Linq;

class Program
{
    static void Main()
    {
        var numbers = new[] { 1, 2, 3 };
        var doubled = from n in numbers select /*[*/n * 2/*]*/;
        if (doubled.Sum() != 12)
        {
            throw new Exception("Expected 12.");
        }
    }
}
