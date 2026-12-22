// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
// ATTACK e Q
// ATTACK f D2
using System;
class B
{
    protected static void M(int x) => Console.WriteLine("protected M");
    public static void M(long x) => Console.WriteLine("public M");
    protected B(int x) { Console.WriteLine("protected ctor"); }
    public B(long x) { Console.WriteLine("public ctor"); }
    protected void I(int x) => Console.WriteLine("protected I");
    public void I(long x) => Console.WriteLine("public I");

    protected internal static int PI(int x) => 1;
    private protected static int PP(int x) => 1;
    public static int PP(long x) => 100;
}
class P : B
{
    public P() : base(1L) { }
    public static void /*@a*/A() { M(1); }
    public static void /*@b*/Bb() { B.M(1); }
    public static void /*@c*/C(P p) { p.I(1); }
    public static void /*@d*/D() { Console.WriteLine(B.PP(1)); }
    public static void /*@e*/E() { Console.WriteLine(PI(1)); }
    public static void /*@f*/F(P p) { p.I(1); M(1); }
}
class D2 : B { public D2() : base(1L) { } }
class Q { }
class Prog
{
    static void Main() { P.A(); P.Bb(); P.C(new P()); P.D(); P.E(); P.F(new P()); }
}
