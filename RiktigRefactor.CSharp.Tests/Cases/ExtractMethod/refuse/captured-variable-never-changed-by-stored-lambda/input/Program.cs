using System;

class Program
{
    static void Main()
    {
        var limit = 3;
        Func<int, bool> below = n => n < limit;
        /*[*/Func<int, bool> above = n => n > limit;/*]*/
        if (!ReferenceEquals(below.Target, above.Target))
        {
            throw new Exception("Both lambdas capture `limit` of one scope, so they should share the object that holds it.");
        }
    }
}
