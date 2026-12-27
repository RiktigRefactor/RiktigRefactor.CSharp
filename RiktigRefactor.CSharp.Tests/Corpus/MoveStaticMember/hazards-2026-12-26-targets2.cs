// ATTACK a Outer.Inner
// ATTACK b Outer
// ATTACK c D
// ATTACK d D
using System;
class Outer { static int secret = 5; public static int /*@a*/Get() => secret + 1; public class Inner { public static int secret = 50; public static int /*@b*/Own() => secret; } }
class B { public static int /*@c*/Hid() => 1; protected static int prot = 3; public static int /*@d*/Uses() => prot; }
class D : B { public new static int Other() => 2; public static int CallsHid() => Hid(); }
class P { static void Main() { Console.WriteLine(Outer.Get()); Console.WriteLine(Outer.Inner.Own()); Console.WriteLine(D.Hid() + B.Hid() + D.CallsHid()); Console.WriteLine(D.Uses()); } }
