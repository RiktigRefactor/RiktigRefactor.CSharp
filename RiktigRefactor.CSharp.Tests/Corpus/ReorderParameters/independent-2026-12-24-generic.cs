// ATTACK a y,x
// ATTACK b f,x
using System;
class P
{
    static string /*@a*/M<T>(T x, T y) => typeof(T).Name + x + y;
    static string /*@b*/G<T, U>(T x, Func<T, U> f) => typeof(T).Name + typeof(U).Name + f(x);
    static void Main()
    {
        Console.WriteLine(M(1, 2L));
        Console.WriteLine(M("a", (object)"b"));
        Console.WriteLine(M(null, "s"));
        Console.WriteLine(G(1, v => v + 0.5));
        Console.WriteLine(G(default(long), v => v.ToString()));
    }
}
