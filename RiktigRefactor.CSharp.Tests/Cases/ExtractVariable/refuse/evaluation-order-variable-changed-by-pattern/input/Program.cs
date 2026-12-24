using System;

static class Extensions
{
    extension(ref int points)
    {
        public int Reset
        {
            get
            {
                points = 1;
                return 0;
            }
        }
    }
}

class Program
{
    static int First(int first, bool second) => first;

    static void Main()
    {
        var points = 0;
        var first = First(points, /*[*/points is { Reset: 0 }/*]*/);
        if (first != 0)
        {
            throw new Exception("first " + first);
        }
    }
}
