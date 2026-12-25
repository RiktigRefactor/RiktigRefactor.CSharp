// ATTACK arr -
// ATTACK arrinit -
// ATTACK box -
// ATTACK concat -
// ATTACK interp -
// ATTACK lam -
// ATTACK mg -
// ATTACK tup -
// ATTACK mut -
// ATTACK unused -
// ATTACK unusedfail -
// ATTACK condarg -
// ATTACK twicefail -
using System;
static class Program
{
    static bool Same(object p) => ReferenceEquals(p, p);
    static bool SameD(Func<int> p) => ReferenceEquals(p, p);
    static int Set(int[] p) => (p[0] = 5) + p[0] + p[0];
    static int First(int a, int b) => a;
    static int Pick(bool c, int a) => c ? a : 0;
    static int Twice(int a) => a + a;
    static int One() => 1;
    static void Main()
    {
        string s = "a", t = "b";
        int n = 5, z = 0;
        int[] arr = new int[1];
        Console.WriteLine(/*@arr*/Same(new int[1]));
        Console.WriteLine(/*@arrinit*/Same(new[] { 1, 2 }));
        Console.WriteLine(/*@box*/Same(n));
        Console.WriteLine(/*@concat*/Same(s + t));
        Console.WriteLine(/*@interp*/Same($"{s}{t}"));
        Console.WriteLine(/*@lam*/SameD(() => 1));
        Console.WriteLine(/*@mg*/SameD(One));
        Console.WriteLine(/*@tup*/Same((n, n)));
        Console.WriteLine(/*@mut*/Set(new int[1]));
        Console.WriteLine(/*@unused*/First(n, arr.Length));
        try
        {
            Console.WriteLine(/*@unusedfail*/First(n, n / z));
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("div");
        }
        try
        {
            Console.WriteLine(/*@condarg*/Pick(z > 0, n / z));
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("div");
        }
        Console.WriteLine(/*@twicefail*/Twice(arr[0]));
    }
}
