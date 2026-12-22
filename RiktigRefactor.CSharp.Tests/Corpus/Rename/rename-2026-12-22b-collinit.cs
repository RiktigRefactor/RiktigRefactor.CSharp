// ATTACK a Add
// ATTACK b Put
// ATTACK c Add
// ATTACK d Add
using System;
using System.Collections;
class C : IEnumerable
{
    public int N;
    public void /*@a*/Insert(int x) { N += 100 * x; }
    public void /*@b*/Add(long x) { N += (int)x; }
    public IEnumerator GetEnumerator() { yield break; }
}
class D : IEnumerable
{
    public int N;
    public void /*@c*/Push(string s) { N += 1000; }
    public IEnumerator GetEnumerator() { yield break; }
}
static class X
{
    public static void Add(this C c, object o) { c.N += 7; }
    public static void Add(this D c, object o) { c.N += 7; }
    public static void /*@d*/Append(this D c, string o) { c.N += 9; }
}
class P
{
    static void Main()
    {
        var c = new C { 1, 2 };
        Console.WriteLine(c.N);
        var d = new D { "a", "b" };
        Console.WriteLine(d.N);
    }
}
