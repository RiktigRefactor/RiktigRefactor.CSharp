// ATTACK a Equals
// ATTACK b GetHashCode
using System;
struct A : IEquatable<A> { bool IEquatable<A>.Equals(A o) => false; public bool /*@a*/E(A o) => true; public int /*@b*/H() => 1; }
class P { static void Main() { Console.WriteLine(System.Collections.Generic.EqualityComparer<A>.Default.Equals(new A(), new A())); Console.WriteLine(new A().Equals(new A())); } }
