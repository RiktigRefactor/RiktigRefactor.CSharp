// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
class P
{
    static IEnumerable<int> It()
    {
        Console.WriteLine("it start");
        /*@a*/if (false) { yield break; }
        /*@b*/if (1 > 2) { yield return 1; }
        yield return 2;
    }
    static async Task<int> As()
    {
        /*@c*/if (false) await Task.Delay(1);
        return 1;
    }
    static int Sw(int v)
    {
        switch (v)
        {
            case 1:
                /*@d*/if (true) { Console.WriteLine("one"); break; }
            case 2:
                /*@e*/if (false) return 0; else goto default;
            default:
                return v;
        }
        return -1;
    }
    static int Da(bool a, bool b)
    {
        int r = 0;
        if (a) /*@f*/if (true) if (b) r = 1; else r = 2;
        if (a) /*@g*/if (false) r = 3; else if (b) r = 4; else r = 5;
        if (a) r += 10; else /*@h*/if (!false) if (b) r += 20; else r += 30;
        if (a) r += 100; else if (b) r += 200; else /*@i*/if (false) r += 300;
        return r;
    }
    static void Main()
    {
        var e = It(); Console.WriteLine("made"); foreach (var x in e) Console.WriteLine(x);
        Console.WriteLine(As().Result);
        Console.WriteLine(Sw(1) + " " + Sw(2) + " " + Sw(3));
        Console.WriteLine(Da(true, true) + " " + Da(true, false) + " " + Da(false, true) + " " + Da(false, false));
    }
}
