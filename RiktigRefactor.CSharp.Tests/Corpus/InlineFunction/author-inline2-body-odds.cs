// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j - --inline-all
// ATTACK k -
// ATTACK l q=item
#nullable disable
using System;
using System.Collections.Generic;
using System.Linq;
struct Box { public int N; public int Up() => ++N; public readonly int Get() => N; }
class P
{
    static int g;
    static string log = "";
    static int Tuple(int x) { var (a, b) = (x, x + 1); (a, b) = (b, a); return a * 10 + b; }
    static int Pattern(object o) { if (o is not int k) k = -1; return k; }
    static Box Copy(Box box) { var other = box; other.Up(); return other; }
    static int[] Fill(int n) { int[] all = new int[n]; for (var i = 0; i < n; i++) all[i] = i * i; return all; }
    static string Text(string s) { var t = $"<{s,5}>"; t += @"a
  b"; return t + nameof(s); }
    static int Shadow(int x) { { int y = x; g += y; } { int y = 2 * x; g += y; } return g; }
    static long Wide(int x) { long y = x; y <<= 33; return y; }
    static int Late(List<int> xs, int min) { var q = xs.Where(v => v > min); xs.Add(100); return q.Count(); }
    static int Lock(object o) { lock (o) { g++; } return g; }
    static int Sum(params int[] xs) { var s = 0; foreach (var x in xs) s += x; return s; }
    static IEnumerable<int> Lazy(int q) { var r = q; return Enumerable.Range(0, 3).Select(z => z * r); }
    static int Chk(int x) { checked { x += 1; } unchecked { x += int.MaxValue; } return x; }
    static void Main()
    {
        Console.WriteLine(/*@a*/Tuple(3));
        Console.WriteLine(/*@b*/Pattern("z") + Pattern(4));
        var box = new Box(); Console.WriteLine(/*@c*/Copy(box).Get() + box.N);
        foreach (var v in /*@d*/Fill(4)) Console.Write(v);
        Console.WriteLine(/*@e*/Text("q"));
        int x = 5;
        g = /*@f*/Shadow(x);
        Console.WriteLine(g);
        Console.WriteLine(/*@g*/Wide(x));
        var xs = new List<int> { 1, 9 };
        int min = 3;
        var late = /*@h*/Late(xs, min);
        min = 200;
        Console.WriteLine(late);
        var y = /*@i*/Lock(log);
        Console.WriteLine(y);
        try { Console.WriteLine(/*@k*/Chk(int.MaxValue)); } catch (OverflowException) { Console.WriteLine("o"); }
        var all = new List<IEnumerable<int>>();
        for (var i = 0; i < 3; i++)
        {
            var one = /*@l*/Lazy(i);
            all.Add(one);
        }
        foreach (var one in all) Console.Write(string.Join(",", one) + ";");
        U();
    }
    static void U()
    {
        var z = /*@j*/Tuple(4);
        Console.WriteLine(z);
    }
}
