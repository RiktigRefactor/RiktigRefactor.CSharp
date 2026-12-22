// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
using System;
using System.Runtime.CompilerServices;
class P
{
    static int /*@a*/Secret() => 42;
    static int /*@b*/count = 7;
    public static int /*@c*/Pub() => 9;
    public static int UseAll() => Secret() + count;
}
class Q { }
class Prog
{
    [UnsafeAccessor(UnsafeAccessorKind.StaticMethod, Name = "Secret")] extern static int CallSecret(P? p);
    [UnsafeAccessor(UnsafeAccessorKind.StaticField)] extern static ref int count(P? p);
    [UnsafeAccessor(UnsafeAccessorKind.StaticMethod)] extern static int Pub(P? p);
    static void Main() { Console.WriteLine(CallSecret(null) + count(null) + Pub(null) + P.Pub()); }
}
