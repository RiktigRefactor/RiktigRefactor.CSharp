// ATTACK a op_Equality
// ATTACK b op_Inequality
// ATTACK c Same
// ATTACK d op_Equality
// ATTACK e op_Implicit
// ATTACK f op_Explicit
using System;
using System.Linq.Expressions;
class F
{
    public static bool /*@a*/Eq(F a, F b) => true;
    public static bool /*@b*/Ne(F a, F b) => false;
}
class G { public static bool /*@c*/op_Equality(G a, G b) => true; }
interface IH { }
class H : IH { public static bool /*@d*/Eq(IH a, IH b) => true; public static int /*@e*/ToI(H h) => 7; public static H /*@f*/FromI(IH h) => new H(); }
class P
{
    static void Main()
    {
        Expression<Func<F, F, bool>> e1 = (a, b) => a == b;
        Expression<Func<F, F, bool>> e2 = (a, b) => a != b;
        Expression<Func<F, bool>> e3 = a => a == null;
        Console.WriteLine($"{e1.Compile()(new F(), new F())} {e2.Compile()(new F(), new F())} {e3.Compile()(new F())}");
        Expression<Func<G, G, bool>> e4 = (a, b) => a == b;
        Console.WriteLine(e4.Compile()(new G(), new G()));
        Expression<Func<IH, IH, bool>> e5 = (a, b) => a == b;
        Expression<Func<IH, H>> e6 = a => (H)a;
        Console.WriteLine(e5.Compile()(new H(), new H()));
        var h = new H(); Console.WriteLine(ReferenceEquals(e6.Compile()(h), h));
    }
}
