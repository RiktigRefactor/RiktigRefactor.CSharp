// ATTACK a Q
// ATTACK b Q2
// ATTACK c Q2
// ATTACK d Q3
// ATTACK e Q2
// ATTACK f Q4
using System;
using System.Diagnostics.CodeAnalysis;
[Experimental("EXP001")]
class Q { }
[Experimental("EXP002")]
class P1
{
    public static int Other() => 1;
    public static int /*@b*/B() => Other();
    public static int /*@c*/C() => 5;
    public static int Use() => B() + C();
    [Obsolete("no", true)] public static int Old() => 1;
    [Obsolete("no", true)] public static int /*@e*/E() => Old();
}
[Obsolete("gone", true)] class Q3 { }
[Obsolete] class Q4 { }
class Q2 { }
class P
{
    public static int /*@a*/A() => 1;
    public static int /*@d*/D() => 1;
    public static int /*@f*/F() => 1;
    static void Main() { Console.WriteLine(A() + D() + F()); }
}
