// ATTACK a B
// ATTACK b D
// ATTACK c P.Inner
// ATTACK d Outer
// ATTACK e B
// ATTACK f P.Inner
// ATTACK g P.Inner --widen-accessibility
// ATTACK h D
// ATTACK i Outer.Sib
// ATTACK j B
// ATTACK k D --widen-accessibility
// ATTACK l B --widen-accessibility
using System;
class B
{
    protected static int Prot() => 10;
    public static int BPub() => 20;
}
class P : B
{
    static int priv = 1;
    public static int /*@a*/A() => 1 + BPub();
    public static int /*@b*/Bm() => 2 + BPub();
    public static int /*@c*/C() => 3 + priv;
    public static int /*@e*/E() => Prot();
    static int /*@f*/F() => 6;
    static int /*@g*/G() => 7 + priv;
    public static int /*@h*/H() => Prot() + priv;
    public static int /*@j*/J() => priv;
    protected static int /*@k*/K() => Prot() + 1;
    protected static int /*@l*/L() => Prot() + 2;
    public static int Use() => A() + Bm() + C() + E() + F() + G() + H() + J() + K() + L();
    public class Inner { public static int Use2() => A() + C() + F(); }
}
class D : P { public static int Use3() => A() + Bm() + D.A() + P.Bm() + B.BPub() + K() + L(); }
class D2 : P { public static int Use4() => A() + Bm() + D2.A() + D2.Bm() + K(); }
class Outer
{
    static int secret = 100;
    public class Src { public static int /*@d*/Dd() => secret + 1; public static int /*@i*/I() => secret + 2; public static int U() => Dd() + I(); }
    public class Sib { public static int V() => Src.Dd() + Src.I(); }
}
class Prog { static void Main() { Console.WriteLine(P.Use() + " " + P.Inner.Use2() + " " + D.Use3() + " " + D2.Use4() + " " + Outer.Src.U() + " " + Outer.Sib.V() + " " + D.A() + D2.Bm()); } }
