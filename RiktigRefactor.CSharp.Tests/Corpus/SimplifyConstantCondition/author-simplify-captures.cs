// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    int _f = 1;
    void Run()
    {
        var all = new List<Action>();
        for (int i = 0; i < 2; i++)
        {
            int k = i;
            all.Add(() => { /*@a*/if (false) { k++; } Console.WriteLine("x"); });
        }
        Console.WriteLine(all[0] == all[1]);
        var more = new List<Action>();
        for (int i = 0; i < 2; i++)
        {
            int k = i;
            more.Add(() => Console.WriteLine(_f));
            /*@b*/if (false) { Action z = () => Console.WriteLine(_f + k); z(); }
        }
        Console.WriteLine(more[0] == more[1]);
        var third = new List<Action>();
        for (int i = 0; i < 2; i++)
        {
            int k = i;
            void Local() { /*@c*/if (false) { k++; } }
            third.Add(Local);
        }
        Console.WriteLine(third[0] == third[1]);
        var fourth = new List<Action>();
        for (int i = 0; i < 2; i++)
        {
            int k = i, j = i;
            fourth.Add(() => k++);
            /*@d*/if (false) { Action z = () => j++; z(); }
        }
        Console.WriteLine(fourth[0] == fourth[1]);
    }
    static void Main() => new P().Run();
}
