// ATTACK sel Add
using System;
using System.Collections.Generic;
using System.Linq;
class C : System.Collections.IEnumerable {
    public List<int> items = new();
    public System.Collections.IEnumerator GetEnumerator() => items.GetEnumerator();
    public C Make() { int x = 5; /*[sel*/items.Add(x);/*]sel*/ return new C { 1, 2 }; }
}
static class Ext { public static void Add(this C c, int v) { c.items.Add(v); Console.WriteLine("ext add " + v); } }
class P { static void Main() { Console.WriteLine(new C().Make().items.Count); } }
