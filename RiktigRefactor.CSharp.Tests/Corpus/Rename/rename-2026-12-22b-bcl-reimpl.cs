// ATTACK a Dispose
// ATTACK b Clear
// ATTACK c CompareTo
// ATTACK d ToString
// ATTACK e Clone
// ATTACK f Equals
// ATTACK g GetHashCode
// ATTACK h Report
// ATTACK i Contains
// ATTACK j Compare
// ATTACK k TryFormat
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
class My : MemoryStream, IDisposable { public void /*@a*/Shut() => Console.WriteLine("My.Shut"); }
class MyColl : Collection<int>, ICollection<int>
{
    public void /*@b*/Wipe() => Console.WriteLine("MyColl.Wipe");
    public bool /*@i*/Has(int x) { Console.WriteLine("MyColl.Has"); return true; }
}
class BaseCmp : IComparable<BaseCmp> { public int CompareTo(BaseCmp? o) => 0; }
class Cmp : BaseCmp, IComparable<BaseCmp> { public int /*@c*/Rank(BaseCmp? o) => -1; }
class BaseFmt : IFormattable { public string ToString(string? f, IFormatProvider? p) => "base fmt"; }
class Fmt : BaseFmt, IFormattable { public string /*@d*/Render(string? f, IFormatProvider? p) => "derived fmt"; }
class BaseCl : ICloneable { public object Clone() => "base clone"; }
class Cl : BaseCl, ICloneable { public object /*@e*/Copy() => "derived copy"; }
class BaseEq : IEqualityComparer<int> { public bool Equals(int a, int b) => a == b; public int GetHashCode(int a) => a; }
class Eq : BaseEq, IEqualityComparer<int> { public bool /*@f*/Same(int a, int b) => true; public int /*@g*/Hash(int a) => 0; }
class Pr : Progress<int>, IProgress<int> { public void /*@h*/Tell(int v) => Console.WriteLine("Pr.Tell " + v); }
class MyComparer : Comparer<int>, IComparer<int>
{
    public override int Compare(int a, int b) => a.CompareTo(b);
    public int /*@j*/Rev(int a, int b) => b.CompareTo(a);
}
class BaseSf : ISpanFormattable
{
    public string ToString(string? f, IFormatProvider? p) => "sf";
    public bool TryFormat(Span<char> d, out int n, ReadOnlySpan<char> f, IFormatProvider? p) { "base".CopyTo(d); n = 4; return true; }
}
class Sf : BaseSf, ISpanFormattable { public bool /*@k*/Put(Span<char> d, out int n, ReadOnlySpan<char> f, IFormatProvider? p) { "derv".CopyTo(d); n = 4; return true; } }
class P
{
    static void Main()
    {
        using (var m = new My()) { }
        ICollection<int> c = new MyColl(); c.Add(1); c.Clear(); Console.WriteLine(c.Contains(5));
        var l = new List<BaseCmp> { new Cmp(), new Cmp() }; l.Sort(); Console.WriteLine(((IComparable<BaseCmp>)l[0]).CompareTo(l[1]));
        Console.WriteLine($"{new Fmt():x}");
        Console.WriteLine(((ICloneable)new Cl()).Clone());
        var d = new Dictionary<int, int>(new Eq()) { [1] = 1 }; Console.WriteLine(d.ContainsKey(2));
        ((IProgress<int>)new Pr()).Report(3);
        var arr = new[] { 1, 3, 2 }; Array.Sort(arr, (IComparer<int>)new MyComparer()); Console.WriteLine(arr[0]);
        Console.WriteLine($"{new Sf()}");
    }
}
