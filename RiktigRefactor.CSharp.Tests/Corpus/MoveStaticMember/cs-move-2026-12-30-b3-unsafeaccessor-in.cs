// ATTACK a Q
using System; using System.Runtime.CompilerServices;
class P
{
    public static int /*@a*/F() => 1;
    static void Main() { try { Console.WriteLine(A.F(null!)); } catch (Exception e) { Console.WriteLine(e.GetType()); } Console.WriteLine(F()); }
}
class A { [UnsafeAccessor(UnsafeAccessorKind.StaticMethod)] public static extern int F(Q p); }
class Q { }
