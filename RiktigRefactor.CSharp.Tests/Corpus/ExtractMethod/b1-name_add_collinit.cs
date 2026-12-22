// ATTACK sel Add
using System;
using System.Collections.Generic;
using System.Linq;
class C : System.Collections.IEnumerable {
    public List<int> items = new();
    public System.Collections.IEnumerator GetEnumerator() => items.GetEnumerator();
    public static C Make() { int x = 5; int y = /*[sel*/x + 1/*]sel*/; return new C { 1, 2, y }; }
}
static class Ext { public static void Add(this C c, int v) { c.items.Add(v); Console.WriteLine("ext add " + v); } }
class P { static void Main() { Console.WriteLine(C.Make().items.Count); } }
