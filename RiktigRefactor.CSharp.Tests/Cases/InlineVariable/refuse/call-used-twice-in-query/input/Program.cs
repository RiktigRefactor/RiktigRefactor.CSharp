using System;
using System.Linq;

class Program
{
    static int calls;

    static int Next()
    {
        calls++;
        return 1;
    }

    static void Main()
    {
        var numbers = new[] { 1, 2, 3 };
        var /*|*/limit = Next();
        var big = from number in numbers where number > limit select number - limit;
        if (big.Count() != 2 || calls != 1)
        {
            throw new Exception("calls " + calls);
        }
    }
}
