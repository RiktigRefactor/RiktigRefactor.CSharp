// ATTACK a PrintIt
// ATTACK b Eq
using System;
record R(int V) { protected virtual bool /*@a*/PrintMembers(System.Text.StringBuilder b) { b.Append("x"); return true; } public virtual bool /*@b*/Equals(R? r) => false; public override int GetHashCode() => 1; }
class P { static void Main() { Console.WriteLine(new R(1).ToString()); Console.WriteLine(new R(1) == new R(1)); } }
