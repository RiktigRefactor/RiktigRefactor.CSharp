// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
// ATTACK g Extracted
using System;
using System.Collections;
using System.Collections.Generic;
struct S : IEnumerable<int>
{
    public int calls;
    int pin;
    public event Action? Ev;
    public IEnumerator<int> GetEnumerator() { calls++; yield return 1; }
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    [System.Diagnostics.CodeAnalysis.UnscopedRef] public ref int GetPinnableReference() { calls += 10; return ref pin; }
    public void Fire() => Ev?.Invoke();
    public void Add(int x) { calls += x; }
}
unsafe class P
{
    static void Main()
    {
        S s = default;
        /*[a*/foreach (var q in s) Console.WriteLine(q);/*]a*/
        Console.WriteLine(s.calls);
        S s3 = default;
        /*[b*/fixed (int* p = s3) { Console.WriteLine(*p); }/*]b*/
        Console.WriteLine(s3.calls);
        /*[c*/int[] arr = [.. s];/*]c*/
        Console.WriteLine(s.calls + arr.Length);
        /*[d*/s.Ev += () => Console.WriteLine("ev");/*]d*/
        s.Fire();
        var list = /*[e*/new List<int>(s)/*]e*/;
        Console.WriteLine(s.calls + list.Count);
        var s2 = /*[f*/new S { 5, 6 }/*]f*/;
        Console.WriteLine(s2.calls);
        Console.WriteLine(/*[g*/string.Join(",", s)/*]g*/ + s.calls);
    }
}
