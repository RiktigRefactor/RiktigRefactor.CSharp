// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
using System;
using System.Runtime.CompilerServices;
class P
{
    public static int /*@a*/Pub() => 9;
    public static int /*@b*/Pub2() => 8;
    public static int /*@c*/Pub3() => 7;
    public static int /*@d*/Pub4 = 6;
}
class Q { }
class Prog
{
    const string N = "Pub2";
    const string N3 = $"{"Pub"}3";
    [UnsafeAccessor(UnsafeAccessorKind.StaticMethod, Name = nameof(P.Pub))] extern static int C1(P? p);
    [UnsafeAccessor(UnsafeAccessorKind.StaticMethod, Name = N)] extern static int C2(P? p);
    [UnsafeAccessor(UnsafeAccessorKind.StaticMethod, Name = N3)] extern static int C3(P? p);
    [UnsafeAccessor(UnsafeAccessorKind.StaticField, Name = "Pub" + "4")] extern static ref int C4(P? p);
    static void Main() { Console.WriteLine(C1(null) + C2(null) + C3(null) + C4(null) + P.Pub() + P.Pub2() + P.Pub3() + P.Pub4); }
}
