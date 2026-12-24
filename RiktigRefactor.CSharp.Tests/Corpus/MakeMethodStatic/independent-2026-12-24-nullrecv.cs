// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
using System;
class C
{
    public int F = 3;
    public int /*@a*/NoThis() => 7;
    public int /*@b*/UsesThis() => F;
    public int /*@c*/LateThis(Func<int> g) => g() + F;
    public int /*@d*/CondThis(bool u) => u ? F : 0;
}
class P
{
    static int n;
    static int G() => ++n;
    static string Try(Func<int> f) { try { return "" + f(); } catch (Exception e) { return e.GetType().Name; } }
    static void Main()
    {
        C nul = null;
        Console.WriteLine(Try(() => nul.NoThis()) + n);
        Console.WriteLine(Try(() => nul.UsesThis()) + n);
        Console.WriteLine(Try(() => nul.LateThis(G)) + n);
        Console.WriteLine(Try(() => nul.LateThis(() => throw new InvalidOperationException())) + n);
        Console.WriteLine(Try(() => nul.CondThis(G() > 100)) + n);
        Console.WriteLine(Try(() => nul?.NoThis() ?? -1) + n);
        Console.WriteLine(Try(() => new C().CondThis(true)) + n);
    }
}
