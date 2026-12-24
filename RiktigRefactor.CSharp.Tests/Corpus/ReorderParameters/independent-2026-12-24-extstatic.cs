// ATTACK a y,x
using System;
static class X
{
    public static string /*@a*/Ext(this string s, int x, int y) => s + x + "-" + y;
}
class P
{
    static int n;
    static int N() => ++n;
    static void Main()
    {
        Console.WriteLine("a".Ext(1, 2));
        Console.WriteLine(X.Ext("b", 1, 2));
        Console.WriteLine(X.Ext(y: N(), s: "c" + N(), x: N()));
        Console.WriteLine("d".Ext(N(), N()));
    }
}
