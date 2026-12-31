// ATTACK a Q
using System; using System.Runtime.CompilerServices;
class T { static int F() => 5; }
class P
{
    [UnsafeAccessor(UnsafeAccessorKind.StaticMethod)] public static extern int /*@a*/F(T p);
    static void Main() { Console.WriteLine(F(null!)); }
}
class Q { }
