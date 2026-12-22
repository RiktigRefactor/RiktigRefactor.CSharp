using System;

static class Counting
{
    extension(ref int number)
    {
        public int Next => ++number;
    }
}

class Program
{
    static void Main()
    {
        var count = 1;
        var next = /*[*/count.Next/*]*/;
        if (next != 2 || count != 2)
            throw new Exception("count is " + count);
    }
}
