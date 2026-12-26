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
// ATTACK k -
// ATTACK l -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static int counter, idx;
    static int[] arr = new int[4];
    static P target = new P { name = "first" };
    string name = "";
    int Show(int v) { L(name + v); return v; }
    static int Bump(int by)
    {
        counter += by;
        return counter;
    }
    static int Next(int by)
    {
        idx += by;
        return idx * 10;
    }
    static int Swap(int v)
    {
        target = new P { name = "second" };
        return v + 1;
    }
    static int Fill(int[] data)
    {
        data[0] = 99;
        return data.Length;
    }
    static int AddOne(List<int> items)
    {
        items.Add(1);
        return items.Count;
    }
    static int Read() => counter;
    static void Main()
    {
        var a = counter + /*@a*/Bump(1);
        L(a);
        counter += /*@b*/Bump(1);
        L(counter);
        arr[idx] = /*@c*/Next(1);
        L(string.Join(",", arr));
        var d = target.Show(/*@d*/Swap(1));
        L(d);
        var e = arr[0] + /*@e*/Fill(arr);
        L(e);
        var list = new List<int>();
        var f = list.Count + /*@f*/AddOne(list);
        L(f);
        var g = $"{counter} {/*@g*/Bump(1)}";
        L(g);
        var h = (counter, /*@h*/Bump(1));
        L(h);
        var i = Read() + /*@i*/Bump(1);
        L(i);
        L(counter * 100 + /*@j*/Bump(1));
        var k = new[] { counter, /*@k*/Bump(1), counter };
        L(string.Join(",", k));
        if (counter + /*@l*/Bump(1) > 3)
        {
            L("big " + counter);
        }
    }
}
