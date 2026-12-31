// ATTACK a CompareTo
// ATTACK b Equals
// ATTACK c ToString
// ATTACK d GetHashCode
using System;
class A { public int /*@a*/N(A? o) => 0; public virtual bool /*@b*/E(object? o) => true; public virtual string /*@c*/T() => "t"; public virtual int /*@d*/H() => 3; }
class P { static void Main() { object a = new A(); Console.WriteLine(a.Equals(1)); Console.WriteLine(a.ToString()); Console.WriteLine(a is IComparable<A>); } }
