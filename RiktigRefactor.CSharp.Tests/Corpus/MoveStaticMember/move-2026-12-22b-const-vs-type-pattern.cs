// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
using System;
class Foo { }
class Bar { }
class Baz { }
enum Qux { A }
class P
{
    public const string /*@a*/Foo = "x";
    public const int /*@b*/Bar = 1;
    public static readonly object /*@c*/Baz = 1;
    public const Qux /*@d*/Qux = global::Qux.A;
}
class Q
{
    public static string Run(object o)
    {
        string r = "";
        r += o is Foo ? "isFoo " : "notFoo ";
        switch (o) { case Bar: r += "caseBar "; break; default: r += "default "; break; }
        r += o switch { Foo => "sFoo", Bar => "sBar", _ => "s_" };
        r += o is Foo or Bar ? " or" : " nor";
        r += o is Baz ? " baz" : " nobaz";
        r += o is Qux ? " qux" : " noqux";
        r += o is not Foo ? " notfoo" : " foo";
        return r;
    }
}
class Prog { static void Main() { Console.WriteLine(Q.Run(new Foo())); Console.WriteLine(Q.Run(new Bar())); Console.WriteLine(Q.Run("x")); Console.WriteLine(Q.Run(1)); Console.WriteLine(Q.Run(Qux.A)); Console.WriteLine(P.Foo + P.Bar + P.Baz + P.Qux); } }
