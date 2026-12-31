// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
using System; using System.Runtime.CompilerServices;
class P
{
    public static int /*@a*/F() => 1;
    public static int /*@b*/X = 3;
    static int /*@c*/G() => 7;
    public static int UG() => G();
    static void Main() { try { Console.WriteLine(A.F(null!)); Console.WriteLine(A.X(null!)); Console.WriteLine(A.G(null!)); } catch (Exception e) { Console.WriteLine(e.GetType()); } Console.WriteLine(F() + X); }
}
class A { [UnsafeAccessor(UnsafeAccessorKind.StaticMethod)] public static extern int F(P p);
 [UnsafeAccessor(UnsafeAccessorKind.StaticField, Name = nameof(P.X))] public static extern ref int X(P p);
 [UnsafeAccessor(UnsafeAccessorKind.StaticMethod, Name = "G")] public static extern int G(P p); }
class Q { }
