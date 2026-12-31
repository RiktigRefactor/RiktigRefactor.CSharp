// ATTACK a PrintMembers
// ATTACK b EqualityContract
// ATTACK c Equals
// ATTACK d ToString
using System;
record R(int V) { bool /*@a*/F(System.Text.StringBuilder b) { b.Append("x"); return true; } Type /*@b*/G => typeof(int); bool /*@c*/H(R r) => false; string /*@d*/K() => "k"; }
class P { static void Main() { Console.WriteLine(new R(1).ToString()); Console.WriteLine(new R(1).Equals(new R(1))); } }
