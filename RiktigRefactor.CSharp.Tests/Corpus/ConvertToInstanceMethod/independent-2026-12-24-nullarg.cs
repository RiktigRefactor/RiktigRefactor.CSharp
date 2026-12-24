// ATTACK a o
// ATTACK b o
// ATTACK c o
// ATTACK d o
// ATTACK e s
// ATTACK f o
// ATTACK g o
using System;
class Order
{
    public int Count;
    public static bool /*@a*/IsEmpty(Order o) => o == null || o.Count == 0;
    public static int /*@b*/Size(Order o) => o.Count;
    public static int /*@c*/Later(Order o, Func<int> g) => g() + o.Count;
    public static int /*@d*/Never(Order o, int x) => x;
    public static int /*@f*/Two(Order o, Order p) => o.Count + (p == null ? 1 : 2);
    public static int /*@g*/Swap(int x, Order o) => x - o.Count;
}
struct S
{
    public int F;
    public static int /*@e*/Bump(S s) { s.F++; return s.F; }
}
class Sub : Order { }
class P
{
    static int n;
    static int G() => ++n;
    static Order Mk() { n += 10; return new Order { Count = 3 }; }
    static string Try(Func<object> f) { try { return "" + f(); } catch (Exception e) { return e.GetType().Name; } }
    static void Main()
    {
        Order nul = null;
        var o = new Order { Count = 2 };
        Console.WriteLine(Try(() => Order.IsEmpty(nul)) + Try(() => Order.IsEmpty(o)));
        Console.WriteLine(Try(() => Order.Size(nul)) + Try(() => Order.Size(o)) + n);
        Console.WriteLine(Try(() => Order.Later(nul, G)) + n + Try(() => Order.Later(o, G)) + n);
        Console.WriteLine(Try(() => Order.Never(nul, G())) + n + Try(() => Order.Never(new Sub(), 1)));
        var s = new S();
        Console.WriteLine(S.Bump(s) + " " + s.F);
        Console.WriteLine(Try(() => Order.Two(o, nul)) + Try(() => Order.Two(o, o)));
        Console.WriteLine(Try(() => Order.Swap(G(), Mk())) + n);
    }
}
