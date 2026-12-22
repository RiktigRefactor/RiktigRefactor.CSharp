// ATTACK a labs
// ATTACK b labs
// ATTACK c labs
// ATTACK d labs
// ATTACK e Go
using System;
using System.Runtime.InteropServices;
partial class Q
{
    public static partial int /*@b*/abs(int x);
    [DllImport("libc")] public static extern int /*@d*/toupper(int x);
}
partial class Q
{
    [DllImport("libc")] public static extern partial int abs(int x);
}
unsafe class P
{
    [DllImport("libc", EntryPoint = "abs")] static extern int /*@e*/Fn(int x);
    static void Main()
    {
        Console.WriteLine(abs(-5));
        Console.WriteLine(Q.abs(-6));
        delegate*<int, int> fp = &Q.toupper;
        Console.WriteLine(fp('a'));
        Func<int, int> f = Q.toupper;
        Console.WriteLine(f('b') + Fn(-1));
        [DllImport("libc")] static extern int /*@a*/abs(int x);
        Local2();
    }
    static void Local2()
    {
        Console.WriteLine(g(-7));
        [DllImport("libc", EntryPoint = nameof(abs))] static extern int g(int x);
        [DllImport("libc")] static extern int /*@c*/abs(int x);
    }
}
