using System;
using System.Runtime.CompilerServices;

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
    static int Run(int points)
    {
        /*[*/_ = (points, "") switch
        {
            ({ Reset: 0 }, _) => "",
            _ => "other",
        };/*]*/
        return points;
    }

    static void Main()
    {
        if (Run(0) != 1)
        {
            throw new Exception("points " + Run(0));
        }
    }
}
