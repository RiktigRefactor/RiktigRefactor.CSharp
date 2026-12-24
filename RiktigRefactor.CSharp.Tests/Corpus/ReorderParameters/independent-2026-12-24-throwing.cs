// ATTACK a y,x
// ATTACK b y,x
// ATTACK c y,x
// ATTACK d y,x
// ATTACK e y,x
using System;
class P
{
    static string /*@a*/M(int x, int y) => x + "-" + y;
    static string /*@b*/N(int x, int y) => x + "-" + y;
    static string /*@c*/O(int x, int y) => x + "-" + y;
    static string /*@d*/Q(int x, long y) => x + "-" + y;
    static string /*@e*/R(int x, int y) => x + "-" + y;
    static string Try(Func<string> f) { try { return f(); } catch (Exception e) { return e.GetType().Name; } }
    static void Main()
    {
        int big = int.MaxValue, zero = 0;
        int? none = null;
        object o = "s";
        int[] arr = new int[1];
        Console.WriteLine(Try(() => M(checked(big + 1), 1 / zero)));
        Console.WriteLine(Try(() => N((int)none, checked(big * 2))));
        Console.WriteLine(Try(() => O(1 % zero, (int)o)));
        Console.WriteLine(Try(() => Q(none.Value, checked(-(long)int.MinValue - long.MaxValue - 5))));
        Console.WriteLine(Try(() => { checked { return R(big + 1, arr[2]); } }));
    }
}
