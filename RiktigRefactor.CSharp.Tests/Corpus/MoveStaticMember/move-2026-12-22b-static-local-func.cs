// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
// ATTACK e Q
// ATTACK f Q
using System;
class P
{
    public static int L() => 100;
    public static int L2(int x) => 200;
    public static int /*@a*/A() { static int L() => 1; return L(); }
    public static int /*@b*/B() { static int Loc() => 2; return Loc(); }
    public static int /*@c*/C() { static int L2(int x) => 3; return L2(1) + L(); }
    public static int /*@d*/D { get { static int L() => 4; return L(); } }
    public static int /*@e*/E() { int L() => 5; return L(); }
    public static int /*@f*/F() { static int Inner() { static int L() => 6; return L(); } return Inner(); }
    static void Main() { Console.WriteLine(A() + " " + B() + " " + C() + " " + D + " " + E() + " " + F()); }
}
class Q { public static int Loc() => -1; }
