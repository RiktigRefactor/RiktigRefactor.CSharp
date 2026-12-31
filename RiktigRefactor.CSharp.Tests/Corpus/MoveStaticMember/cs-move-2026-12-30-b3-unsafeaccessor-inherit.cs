// ATTACK a Q
using System; using System.Runtime.CompilerServices;
class B { protected static int /*@a*/F() => 5; }
class P : B
{
    static void Main() { Console.WriteLine(F()); try { Console.WriteLine(A.F(null!)); } catch (Exception e) { Console.WriteLine(e.GetType()); } }
}
class A { [UnsafeAccessor(UnsafeAccessorKind.StaticMethod)] public static extern int F(B p); }
class Q : B { }
