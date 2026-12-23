// ATTACK a -
// ATTACK b -

using System;
class P
{
    static void T(object? o) => Console.WriteLine(o);
    static void Main() { Run(true); Run(false); }
    static void Run(bool c)
    {
        int x = 0;
        /*@a*/if (c)
        {
            x++;
            T((@"a
            b" + x).Length);
        }
        else
        {
            x--;
            T((@"a
            b" + x).Length);
        }
        /*@b*/if (c)
        {
            x++;
            T(("""
                a
                b
                """ + x).Length);
        }
        else
        {
            x--;
            T(("""
                a
                b
                """ + x).Length);
        }
    }
}
