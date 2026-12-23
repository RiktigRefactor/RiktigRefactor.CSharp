// ATTACK a -
using System;
using System.Collections.Generic;

struct P2
{
    public int v;
    static void Log(object? o) => Console.WriteLine(o);

    void Go(int k)
    {
        if (k % 2 == 0)
        {
            v = 1;
        }
        else
        {
            this = default;
        }
        /*@a*/v += k;
        Log("after");
    }
    public static void Main2()
    {
        for (int k = 0; k < 4; k++)
        {
            try { var s = new P2(); s.Go(k); Log(s.v); } catch (Exception e) { Console.WriteLine(e.GetType().Name + ": " + e.Message); }
            Console.WriteLine("--");
        }
    }
}
class P { static void Main() { P2.Main2(); } }
