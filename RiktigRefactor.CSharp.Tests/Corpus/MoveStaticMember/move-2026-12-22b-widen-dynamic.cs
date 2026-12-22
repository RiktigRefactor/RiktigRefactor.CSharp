// ATTACK a Q --widen-accessibility
// ATTACK b Q --widen-accessibility
// ATTACK c Q --widen-accessibility
// ATTACK d Q --widen-accessibility
using System;
class P
{
    void Run(int x) => Console.WriteLine("Run(int)");
    public void Run(long x) => Console.WriteLine("Run(long)");
    static string F(int x) => "F(int)";
    public static string F(long x) => "F(long)";
    int Val => 1;
    static void Hidden(object o) => Console.WriteLine("hidden");
    public static void /*@a*/A(P p) { p.Run(1); }
    public static void /*@b*/B() { Console.WriteLine(F(1)); }
    public static void /*@c*/C(P p) { Console.WriteLine(p.Val); }
    static void /*@d*/Priv(int x) => Console.WriteLine("Priv(int)");
    public static void Priv(long x) => Console.WriteLine("Priv(long)");
    public static void CallPriv() { Priv(1); }
}
class Q { public static void Priv(long x) => Console.WriteLine("Q.Priv(long)"); }
class Prog
{
    static void Main()
    {
        dynamic d = new P(); d.Run(1);
        dynamic one = 1; Console.WriteLine(P.F(one));
        try { Console.WriteLine(d.Val); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
        P.Priv(one); Q.Priv(one); P.CallPriv();
        P.A(new P()); P.B(); P.C(new P());
    }
}
