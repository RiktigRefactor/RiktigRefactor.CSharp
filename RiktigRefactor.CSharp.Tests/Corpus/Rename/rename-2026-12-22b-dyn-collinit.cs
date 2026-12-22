// ATTACK a Add
// ATTACK b Insert
// ATTACK c Add
// ATTACK d Dispose
// ATTACK e GetEnumerator
// ATTACK f Add
using System;
using System.Collections;
using System.Collections.Generic;
class C : IEnumerable
{
    public void Add(object o) => Console.WriteLine("Add(object)");
    public void /*@a*/Insert(string s) => Console.WriteLine("Insert(string)");
    public IEnumerator GetEnumerator() { yield break; }
}
class C2 : IEnumerable
{
    public void /*@b*/Add(string s) => Console.WriteLine("C2.Add(string)");
    public void Add(object o) => Console.WriteLine("C2.Add(object)");
    public IEnumerator GetEnumerator() { yield break; }
}
class C3 : List<object>
{
    public void /*@c*/Put(string s) => Console.WriteLine("C3.Put(string)");
}
class C4 : List<object>
{
    public void /*@f*/Put(string s, int extra = 0) => Console.WriteLine("C4.Put(string,int)");
}
class Res { public void /*@d*/Close() => Console.WriteLine("Res.Close"); public IEnumerator /*@e*/Items() { yield return 1; } }
class P
{
    static void Main()
    {
        dynamic d = "str";
        var c = new C { d };
        var c2 = new C2 { d };
        var c3 = new C3 { d }; Console.WriteLine(c3.Count);
        var c4 = new C4 { d }; Console.WriteLine(c4.Count);
        dynamic r = new Res();
        try { using (r) { } } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
        try { foreach (var x in r) { Console.WriteLine(x); } } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
    }
}
