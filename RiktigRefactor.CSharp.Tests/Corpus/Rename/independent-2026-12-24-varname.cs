// ATTACK a var
// ATTACK b dynamic
// ATTACK c nint
// ATTACK d unmanaged
// ATTACK e notnull
// ATTACK f @var
// ATTACK g record
// ATTACK h scoped
// ATTACK i file
// ATTACK j required
using System;
class /*@a*//*@b*//*@c*//*@d*//*@e*//*@f*//*@g*//*@h*//*@i*//*@j*/Num
{
    public int V;
    public static implicit operator Num(int i) => new Num { V = i * 10 };
    public override string ToString() => "Num" + V;
}
class G<T> where T : unmanaged { public string N => typeof(T).Name; }
class H<T> where T : notnull { public string N => typeof(T).Name; }
class P
{
    static string K(object o) => o.GetType().Name;
    static string K(int o) => "int";
    static void Main()
    {
        var x = 1;
        Console.WriteLine(K(x));
        dynamic d = 2;
        Console.WriteLine(K(d));
        nint n = 3;
        Console.WriteLine(K(n));
        Console.WriteLine(new G<int>().N + new H<int>().N);
        foreach (var q in new[] { 1 }) Console.WriteLine(K(q));
        Num z = 5;
        Console.WriteLine(z);
    }
}
