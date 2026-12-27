// ATTACK a M
// ATTACK b M
using System; using System.Runtime.CompilerServices;
class A { public string M(object o) => "obj"; [OverloadResolutionPriority(1)] public string /*@a*/N(object o, int x = 0) => "prio"; }
class B : A { public string /*@b*/K(string s) => "str"; }
class P { static void Main() { Console.WriteLine(new A().M("s")); Console.WriteLine(new B().M("s")); Console.WriteLine(new A().N(1) + new B().K("")); } }
