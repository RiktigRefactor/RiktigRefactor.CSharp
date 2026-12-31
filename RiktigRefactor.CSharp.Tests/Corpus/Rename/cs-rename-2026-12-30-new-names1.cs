// ATTACK a var
// ATTACK b dynamic
// ATTACK c nint
// ATTACK d _
// ATTACK e notnull
using System;
class /*@a*/A { public static implicit operator A(int i) => new A(); } class /*@b*/B { } struct /*@c*/C { public int F() => 1; } class /*@d*/U { } class /*@e*/V { }
class P { static T F<T>(T t) where T : V => t; static void Main() { var x = 1; dynamic y = "s"; nint z = 4; Console.WriteLine(x.GetType() + " " + y.Length + z); object o = 3; Console.WriteLine(o is C ? 1 : 2); if (o is int _) Console.WriteLine("i"); _ = new C().F(); _ = F(new V()); switch (o) { case U: break; case int: Console.WriteLine("int"); break; } } }
