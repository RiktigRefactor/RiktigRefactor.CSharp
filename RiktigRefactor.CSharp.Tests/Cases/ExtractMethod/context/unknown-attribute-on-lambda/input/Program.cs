using System;

[AttributeUsage(AttributeTargets.Method)]
class TracedAttribute : Attribute
{
}

class Program
{
    static void Main()
    {
        Func<int, int> twice = [Traced] (value) => /*[*/value * 2/*]*/;
        if (twice(4) != 8)
        {
            throw new Exception("The result should be 8.");
        }
    }
}
