// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j -
using System;
using System.Collections.Generic;
interface IThing { void Do(bool c) { if (c) { Console.WriteLine("t");
        }
        else
        {
            Console.WriteLine("e");
        }
        /*@a*/Console.WriteLine("iface");
    }
    static abstract void SDo(bool c);
}
class Thing : IThing { public static void SDo(bool c) { } }
class Prim(int seed)
{
    public int Seed
    {
        get
        {
            if (seed > 0)
            {
                seed--;
            }
            else
            {
                seed++;
            }
            /*@b*/return field = seed * 2;
        }
        init
        {
            if (value > 0)
            {
                Console.WriteLine("init+");
            }
            else
            {
                Console.WriteLine("init-");
            }
            /*@c*/field = seed = value;
        }
    }
    public event Action E
    {
        add
        {
            if (seed > 0)
            {
                Console.WriteLine("add+");
            }
            else
            {
                Console.WriteLine("add-");
            }
            /*@d*/value();
        }
        remove { }
    }
    public static Prim operator +(Prim a, int b)
    {
        if (b > 0)
        {
            Console.WriteLine("op+");
        }
        else
        {
            Console.WriteLine("op-");
        }
        /*@e*/return new Prim(a.Seed + b);
    }
    static Prim()
    {
        if (DateTime.MinValue.Year == 1)
        {
            Console.WriteLine("cctor t");
        }
        else
        {
            Console.WriteLine("cctor e");
        }
        /*@f*/Console.WriteLine("cctor S");
    }
}
static class Exts
{
    extension(int n)
    {
        public string Sign()
        {
            string s;
            if (n > 0)
            {
                s = "+";
            }
            else
            {
                s = "-";
            }
            /*@g*/s += n;
            return s;
        }
    }
}
struct St
{
    int v;
    public St(bool c)
    {
        if (c)
        {
            v = 1;
        }
        else
        {
            v = 2;
        }
        /*@h*/this = new St { v = v * 10 };
        Console.WriteLine(v);
    }
}
class P
{
    static Func<bool, int> F = c =>
    {
        int n;
        if (c)
        {
            n = 1;
        }
        else
        {
            n = 2;
        }
        /*@i*/return n * 3;
    };
    static void Main()
    {
        ((IThing)new Thing()).Do(true); ((IThing)new Thing()).Do(false);
        var p = new Prim(2) { Seed = -1 };
        Console.WriteLine(p.Seed); Console.WriteLine(p.Seed);
        p.E += () => Console.WriteLine("ev");
        p = p + 3; p = p + -9; Console.WriteLine(p.Seed);
        Console.WriteLine(5.Sign() + (-5).Sign());
        new St(true); new St(false);
        Console.WriteLine(F(true) + F(false));
        foreach (var c in new[] { true, false })
        {
            switch (c)
            {
                case true:
                case false:
                    if (c)
                    {
                        Console.WriteLine("sw t");
                    }
                    else
                    {
                        Console.WriteLine("sw e");
                    }
                    /*@j*/Console.WriteLine("sw S");
                    break;
            }
        }
    }
}
