// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
// ATTACK g Extracted
// ATTACK h Extracted
using System;
using System.Collections;
using System.Collections.Generic;
interface IInc { void Inc(); int Value { get; set; } int this[int i] { get; } }
struct Cnt : IInc, IEnumerable<int>, IDisposable
{
    int v;
    public void Inc() => v++;
    public int Value { get => v; set => v = value; }
    public int this[int i] => v += i;
    public override string ToString() => "Cnt" + v++;
    public override int GetHashCode() => v++;
    public override bool Equals(object? o) { v++; return false; }
    public IEnumerator<int> GetEnumerator() { v += 100; yield return 1; }
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    public void Dispose() { v += 1000; }
}
class P
{
    static void A<T>(T t) where T : IInc { /*[a*/t.Inc();/*]a*/ Console.WriteLine(t.Value); }
    static void B<T>(T t) where T : IInc { Console.WriteLine(/*[b*/t.ToString()/*]b*/); Console.WriteLine(t.Value); }
    static void C<T>(T t) where T : IInc { /*[c*/t.Value = 7;/*]c*/ Console.WriteLine(t.Value); }
    static void D<T>(T t) where T : IInc { Console.WriteLine(/*[d*/t[5]/*]d*/); Console.WriteLine(t.Value); }
    static void E<T>(T t) where T : IInc, IEnumerable<int> { /*[e*/foreach (var q in t) Console.WriteLine(q);/*]e*/ Console.WriteLine(t.Value); }
    static void F<T>(T t) where T : IInc { Console.WriteLine(/*[f*/t.GetHashCode() + (t.Equals(null) ? 1 : 0)/*]f*/); Console.WriteLine(t.Value); }
    static void G<T>(T t) where T : IInc, IDisposable { /*[g*/using (t) { }/*]g*/ Console.WriteLine(t.Value); }
    static void H<T>(T t) where T : IInc { /*[h*/t.Value++; t.Value += 2;/*]h*/ Console.WriteLine(t.Value); }
    static void Main()
    {
        A(new Cnt()); B(new Cnt()); C(new Cnt()); D(new Cnt()); E(new Cnt()); F(new Cnt()); G(new Cnt()); H(new Cnt());
    }
}
