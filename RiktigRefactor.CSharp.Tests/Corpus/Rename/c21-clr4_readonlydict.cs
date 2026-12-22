// ATTACK a TryGetValue
using System; using System.Collections.Generic;
interface ILookup2 { bool TryGetValue(string k, out int v) { v = 7; return true; } }
abstract class B { public abstract bool /*@a*/Probe(string k, ref int v); }
class D : B, ILookup2 { public override bool Probe(string k, ref int v) { v = -1; return false; } }
class P { static void Main() { ILookup2 i = new D(); Console.WriteLine(i.TryGetValue("k", out var v) + " " + v); } }
