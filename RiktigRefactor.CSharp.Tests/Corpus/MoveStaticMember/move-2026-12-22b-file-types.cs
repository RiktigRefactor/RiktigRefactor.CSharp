// ATTACK a Q
// ATTACK b Q
// ATTACK c F
// ATTACK d G
// ATTACK e Q
// ATTACK f H
using System;
file class F { public static int Val() => 1; }
file class G { }
class P
{
    public static int /*@a*/A() => F.Val();
    public static int /*@b*/B() => 2;
    public static int /*@c*/C() => 3;
    public static int /*@d*/D() => 4;
    public static int /*@e*/E() => H.Val();
    public static int /*@f*/Ff() => 6;
    public static int Use() => A() + B() + C() + D() + E() + Ff();
}
class H { public static int Val() => 5; }
class Prog { static void Main() { Console.WriteLine(P.Use() + Other.Use()); } }
//// FILE Other.cs
file class Q { public static int B() => -100; public static int E() => -200; }
file class H { public static int Val() => 500; public static int Ff() => -600; }
class Other { public static int Use() => P.B() + P.Ff() + P.E() + Q.B() + H.Val(); }
//// FILE Q.cs
class Q { }
