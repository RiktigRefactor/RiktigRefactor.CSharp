// ATTACK a -
using System;
using System.Collections.Generic;

class P : B
{
    static void Log(object? o) => Console.WriteLine(o);
    public override void Show(int k) => Console.WriteLine("derived " + k);
    void Go(int k)
    {
        if (k % 2 == 0)
        {
            Action<int> Show = v => Log("local");
            Show(1);
        }
        else
        {
            Log("e");
        }
        /*@a*/{ base.Show(k); Show(k); }
        Log("after");
    }
    static void Main()
    {
        for (int k = 0; k < 4; k++)
        {
            try { new P().Go(k); } catch (Exception e) { Console.WriteLine(e.GetType().Name + ": " + e.Message); }
            Console.WriteLine("--");
        }
    }
}
class B { public virtual void Show(int k) => Console.WriteLine("base " + k); }
