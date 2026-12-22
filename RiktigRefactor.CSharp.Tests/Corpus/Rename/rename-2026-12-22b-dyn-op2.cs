// ATTACK a op_Inequality
// ATTACK b op_LessThan
// ATTACK c op_Subtraction
// ATTACK d op_True
// ATTACK e op_LogicalNot
// ATTACK f op_Increment
// ATTACK g Same
// ATTACK h op_Equality
// ATTACK i op_BitwiseAnd
// ATTACK j op_Equality
using System;
class F
{
    public int V = 1;
    public static bool /*@a*/Ne(F a, F b) => true;
    public static bool /*@b*/Lt(F a, F b) => true;
    public static F /*@c*/Minus(F a, F b) => new F { V = 100 };
    public static bool /*@d*/Truthy(F a) => true;
    public static bool /*@e*/Not(F a) => true;
    public static F /*@f*/Inc(F a) => new F { V = 50 };
    public static F /*@i*/And(F a, F b) => new F { V = 60 };
}
class G
{
    public static bool /*@g*/op_Equality(G a, G b) => true;
}
class H
{
    public static bool /*@h*/Eq(H a, object b) => true;
}
struct S
{
    public static bool /*@j*/Eq(S a, S b) => true;
}
class P
{
    static void Try(Func<object> f) { try { Console.WriteLine(f()); } catch (Exception e) { Console.WriteLine(e.GetType().Name); } }
    static void Main()
    {
        dynamic a = new F(), b = new F();
        Try(() => a != b);
        Try(() => a < b);
        Try(() => (a - b).V);
        Try(() => a ? 1 : 2);
        Try(() => !a);
        Try(() => { a++; return a.V; });
        Try(() => (a & b).V);
        dynamic g1 = new G(), g2 = new G();
        Try(() => g1 == g2);
        dynamic h1 = new H(), h2 = new H();
        Try(() => h1 == h2);
        Try(() => h1 == "str");
        dynamic s1 = new S(), s2 = new S();
        Try(() => s1 == s2);
    }
}
