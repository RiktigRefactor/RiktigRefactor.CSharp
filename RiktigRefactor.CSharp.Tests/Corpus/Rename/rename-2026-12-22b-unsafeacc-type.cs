// ATTACK a Hidden2
// ATTACK b Ns2
// ATTACK c Make2
// ATTACK d Hid
using System;
using System.Runtime.CompilerServices;
namespace /*@b*/Ns
{
    class /*@a*/Hidden { private int v = 5; private static Hidden /*@c*/Make() => new Hidden(); public override string ToString() => "hidden" + v; }
    class Other { public class /*@d*/Hidden { } }
}
static class Acc
{
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    [return: UnsafeAccessorType("Ns.Hidden")]
    public static extern object Create();
    [UnsafeAccessor(UnsafeAccessorKind.StaticMethod, Name = "Make")]
    [return: UnsafeAccessorType("Ns.Hidden")]
    public static extern object Make([UnsafeAccessorType("Ns.Hidden")] object? o);
}
class P
{
    static void Main()
    {
        try { Console.WriteLine(Acc.Create()); Console.WriteLine(Acc.Make(null)); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
        Console.WriteLine(new Ns.Other.Hidden() != null);
    }
}
