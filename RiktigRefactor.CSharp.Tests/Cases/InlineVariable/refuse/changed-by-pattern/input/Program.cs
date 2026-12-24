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
    static void Main()
    {
        var /*|*/points = 0;
        _ = points is { Reset: 0 };
        if (points != 1)
        {
            throw new Exception("points " + points);
        }
    }
}
