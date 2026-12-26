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
using System.Linq;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    struct Counter { public int N; public int Next { get { N++; return N; } } public override string ToString() { N += 10; return "C" + N; } public int this[int i] { get { N += 100; return i; } } public void Deconstruct(out int a, out int b) { N += 1000; a = 1; b = 2; } public readonly int Peek => N; }
    static int UseNext(Counter counter)
    {
        var first = counter.Next;
        return first + counter.Next;
    }
    static string UseText(Counter counter)
    {
        var text = counter.ToString();
        return text;
    }
    static int UseIndex(Counter counter) => counter[3];
    static int UseDecon(Counter counter)
    {
        var (a, b) = counter;
        return a + b;
    }
    static int UsePattern(Counter counter) => counter is { Next: > 0 } ? 1 : 0;
    static int UsePeek(Counter counter) => counter.Peek + 1;
    static int Twice(int width)
    {
        var doubled = width * 2;
        return doubled + width;
    }
    static int Lazy(int min, List<int> items)
    {
        var big = items.Where(x => x > min);
        return big.Count();
    }
    static int Sum(int width, int height) => width + height;
    static void Main()
    {
        var counter = new Counter();
        L(/*@a*/UseNext(counter)); L(counter.N);
        L(/*@b*/UseText(counter)); L(counter.N);
        L(/*@c*/UseIndex(counter)); L(counter.N);
        L(/*@d*/UseDecon(counter)); L(counter.N);
        L(/*@e*/UsePattern(counter)); L(counter.N);
        L(/*@f*/UsePeek(counter)); L(counter.N);
        int width = 4, height = 1;
        var g = /*@g*/Twice(width);
        L(g);
        var items = new List<int> { 1, 5, 9 };
        int min = 2;
        var h = /*@h*/Lazy(min, items);
        L(h);
        var i = /*@i*/Sum(width, width = 7) + (height = 3) + /*@j*/Sum(height, width);
        L(i);
    }
}
