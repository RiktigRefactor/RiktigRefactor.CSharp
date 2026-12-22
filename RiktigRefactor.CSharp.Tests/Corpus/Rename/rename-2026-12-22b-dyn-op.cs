// ATTACK a op_Addition
// ATTACK b op_Implicit
// ATTACK c op_Equality
// ATTACK d get_Item
// ATTACK e op_UnaryNegation
// ATTACK f Invoke
// ATTACK g op_Explicit
using System;
class F
{
    public int V = 1;
    public static F /*@a*/Plus(F a, F b) => new F { V = 100 };
    public static int /*@b*/ToInt(F a) => 42;
    public static bool /*@c*/Eq(F a, F b) => true;
    public int /*@d*/At(int i) => 7;
    public static F /*@e*/Neg(F a) => new F { V = -1 };
    public int /*@f*/Call() => 9;
    public static long /*@g*/ToLong(F a) => 43;
}
class P
{
    static void Try(Func<object> f) { try { Console.WriteLine(f()); } catch (Exception e) { Console.WriteLine(e.GetType().Name); } }
    static void Main()
    {
        dynamic a = new F(), b = new F();
        Try(() => (a + b).V);
        Try(() => { int i = a; return i; });
        Try(() => a == b);
        Try(() => a[0]);
        Try(() => (-a).V);
        Try(() => a());
        Try(() => (long)a);
    }
}
