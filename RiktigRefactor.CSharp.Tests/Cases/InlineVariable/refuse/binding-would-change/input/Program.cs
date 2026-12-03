using System;

class Program
{
    static void Main()
    {
        var size = 5;
        var /*|*/copy = size;
        Func<int, int> add = size => size + copy;
        var result = add(1);
        if (result != 6)
        {
            throw new Exception("result " + result);
        }
    }
}
