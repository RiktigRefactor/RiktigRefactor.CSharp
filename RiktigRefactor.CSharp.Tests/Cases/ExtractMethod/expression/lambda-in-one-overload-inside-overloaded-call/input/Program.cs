using System;

class Program
{
    static string Describe(int value) => "int " + value;

    static string Describe(long value) => "long " + value;

    static int Apply(Func<int, int> function) => function(2);

    static void Main()
    {
        var factor = 3;
        var described = Describe(Apply(x => /*[*/x * factor + 1/*]*/));
        if (described != "int 7")
        {
            throw new Exception($"Expected the int overload with 7, but got {described}.");
        }
    }
}
