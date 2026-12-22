// ATTACK a Reach
// ATTACK b hidden
// ATTACK c Reach
// ATTACK d hidden2
// ATTACK e fld2
// ATTACK f Reach
// ATTACK g hidden
// ATTACK h secret
// ATTACK i sfld2
// ATTACK j Nm
// ATTACK k secret
using System;
using System.Runtime.CompilerServices;
class T
{
    private int /*@b*/secret() => 1;
    private int /*@d*/secret2() => 2;
    private int /*@e*/fld = 3;
    private static int /*@i*/sfld = 4;
    private static int /*@g*/ssecret() => 5;
    private int /*@h*/other() => 6;
    public int Use() => secret() + secret2() + fld + sfld + ssecret() + other();
}
class B { private int secret3() => 30; public int U() => secret3(); }
class D : B { private int /*@k*/mine() => 40; public int V() => mine(); }
static class Acc
{
    [UnsafeAccessor(UnsafeAccessorKind.Method)] public static extern int /*@a*/secret(T t);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "secret2")] public static extern int /*@c*/Get2(T t);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "fld")] public static extern ref int Fld(T t);
    [UnsafeAccessor(UnsafeAccessorKind.Field)] public static extern ref int /*@f*/fld(T t);
    [UnsafeAccessor(UnsafeAccessorKind.StaticField, Name = "sfld")] public static extern ref int SFld(T? t);
    [UnsafeAccessor(UnsafeAccessorKind.StaticMethod, Name = "ssecret")] public static extern int SS(T? t);
    public const string /*@j*/N = "secret";
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = N)] public static extern int ViaConst(T t);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "secret")] public static extern int OnD(D t);
}
class P
{
    static void Main()
    {
        var t = new T();
        Console.WriteLine(Acc.secret(t) + Acc.Get2(t) + Acc.Fld(t) + Acc.fld(t) + Acc.SFld(null) + Acc.SS(null) + Acc.ViaConst(t) + t.Use());
        try { Console.WriteLine(Acc.OnD(new D())); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
    }
}
