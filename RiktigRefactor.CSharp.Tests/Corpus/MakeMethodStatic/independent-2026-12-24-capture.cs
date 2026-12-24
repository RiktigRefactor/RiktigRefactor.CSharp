// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
using System.Collections.Generic;
class C
{
    int f = 1;
    public Func<int> /*@a*/Later() => () => f++;
    public IEnumerable<int> /*@b*/Seq() { yield return f; f += 10; yield return f; }
    public async System.Threading.Tasks.Task<int> /*@c*/Aw() { await System.Threading.Tasks.Task.Yield(); return f; }
}
class P
{
    static int n;
    static C Make() { n++; return new C(); }
    static void Main()
    {
        var c = new C();
        var l = c.Later();
        Console.WriteLine(l() + l() + " " + (c.Later() == c.Later()) + c.Later().Target.GetType().IsNested);
        C nul = null;
        try { var s = nul.Seq(); Console.WriteLine("lazy"); foreach (var x in s) { } } catch (NullReferenceException) { Console.WriteLine("nre"); }
        try { var t = nul.Aw(); Console.WriteLine("task " + t.IsFaulted); } catch (NullReferenceException) { Console.WriteLine("nre2"); }
        foreach (var x in Make().Seq()) Console.Write(x + " ");
        Console.WriteLine(Make().Aw().Result + " " + n);
    }
}
