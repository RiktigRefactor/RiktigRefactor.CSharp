// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d sum=scale
// ATTACK e sum=count
// ATTACK f sum=total,count=sum
// ATTACK g x=y,y=x
// ATTACK h sum=_
// ATTACK i sum=var
// ATTACK j sum=L
// ATTACK k -
// ATTACK l item=other
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static int total = 1000;
    static int scale = 3;
    static int Calc(int price, int count)
    {
        var sum = price * count;
        sum *= scale;
        return sum + total;
    }
    static int Swap(int x, int y)
    {
        var d = x - y;
        return d * 10 + y;
    }
    static int Each(List<int> items)
    {
        var acc = 0;
        foreach (var item in items) acc += item;
        return acc;
    }
    static int total2() => 5;
    static void A()
    {
        var r = /*@a*/Calc(2, 3);
        L(r + total);
    }
    static void B()
    {
        L(scale);
        var r = /*@b*/Calc(2, 3);
        int sum = r;
        L(sum);
    }
    static void C()
    {
        Func<int> later = () => { int sum = 4; return sum; };
        var r = /*@c*/Calc(2, 3);
        L(r + later());
    }
    static void D()
    {
        var r = /*@d*/Calc(2, 3);
        L(r);
    }
    static void E(int count)
    {
        var r = /*@e*/Calc(2, count);
        L(r);
    }
    static void F()
    {
        var r = /*@f*/Calc(2, 3);
        L(r + total);
    }
    static void G()
    {
        int x = 9, y = 4;
        var r = /*@g*/Swap(y, x);
        L(r);
    }
    static void H()
    {
        var r = /*@h*/Calc(2, 3);
        _ = total2();
        L(r);
    }
    static void I()
    {
        var r = /*@i*/Calc(2, 3);
        var z = 5;
        L(r + z);
    }
    static void J()
    {
        var r = /*@j*/Calc(2, 3);
        L(r);
    }
    static void K()
    {
        foreach (var item in new[] { 1, 2 })
        {
            var r = /*@k*/Each(new List<int> { item, 5 });
            L(r);
        }
    }
    static void M()
    {
        foreach (var item in new[] { 1, 2 })
        {
            var r = /*@l*/Each(new List<int> { item, 5 });
            L(r);
        }
    }
    static void Main() { A(); B(); C(); D(); E(4); F(); G(); H(); I(); J(); K(); M(); }
}
