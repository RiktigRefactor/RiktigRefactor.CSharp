// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static int Calc(int v)
    {
        var field = v * 2;
        return field + 1;
    }
    static int Val(int v)
    {
        var value = v * 3;
        return value + 1;
    }
    int Prop
    {
        get
        {
            var r = /*@a*/Calc(3);
            return r + field;
        }
        set => field = value;
    }
    int Other
    {
        get => field;
        set
        {
            var r = /*@b*/Val(2);
            field = r + value;
        }
    }
    int Third
    {
        get
        {
            var r = /*@c*/Calc(5);
            return r;
        }
        set => field = value;
    }
    static void Main()
    {
        var p = new P { Prop = 100, Other = 10, Third = 1000 };
        L(p.Prop); L(p.Other); L(p.Third);
    }
}
