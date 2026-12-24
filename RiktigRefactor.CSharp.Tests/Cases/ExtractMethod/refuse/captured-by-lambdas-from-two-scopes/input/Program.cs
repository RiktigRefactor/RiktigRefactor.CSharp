using System;

class Program
{
    static void Main()
    {
        var outer = 1;
        if (outer > 0)
        {
            var inner = 2;
            /*[*/Func<int> first = () => outer;
            Func<int> second = () => inner;/*]*/
            if (ReferenceEquals(first.Target, second.Target) || first() + second() != 3)
            {
                throw new Exception("Expected variables of two scopes to be kept in two objects.");
            }
        }
    }
}
