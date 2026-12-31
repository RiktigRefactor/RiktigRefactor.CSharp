// ATTACK a Equals
// ATTACK b Eq
using System;
struct S { public int V; public bool /*@a*/E(object? o) => true; } struct T { public override bool /*@b*/Equals(object? o) => true; public override int GetHashCode() => 1; }
class P { static void Main() { object a = new S { V = 1 }; Console.WriteLine(a.Equals(new S())); Console.WriteLine(new T().Equals(1)); } }
