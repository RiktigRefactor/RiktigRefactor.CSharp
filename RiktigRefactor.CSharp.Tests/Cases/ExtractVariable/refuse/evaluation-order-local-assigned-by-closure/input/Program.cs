using System;

class Program
{
    static void Main()
    {
        var count = 1;
        Func<int> step = () =>
        {
            count = 10;
            return 1;
        };
        int sum;
        sum = count + /*[*/step()/*]*/;
        if (sum != 2)
        {
            throw new Exception($"Expected 2 but got {sum}.");
        }
    }
}
