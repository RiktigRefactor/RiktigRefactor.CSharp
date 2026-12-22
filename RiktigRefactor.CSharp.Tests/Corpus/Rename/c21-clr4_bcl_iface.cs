// ATTACK a TryGetValue
using System; using System.Collections.Generic;
class D : Dictionary<string, int>, IDictionary<string, int> { public virtual bool /*@a*/Find(string k, ref int v) { Console.WriteLine("D.Find"); v = -1; return false; } }
class P { static void Main() { var d = new D { ["k"] = 5 }; IDictionary<string, int> i = d; int v = 0; Console.WriteLine(i.TryGetValue("k", out v) + " " + v); Console.WriteLine(d.TryGetValue("k", out v) + " " + v); } }
