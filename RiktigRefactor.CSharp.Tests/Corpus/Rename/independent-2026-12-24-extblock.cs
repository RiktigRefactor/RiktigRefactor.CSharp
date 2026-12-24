// ATTACK a Length
// ATTACK b t
// ATTACK c Count
// ATTACK d Twice
using System;
using System.Collections.Generic;
static class X
{
    extension(string /*@b*/s)
    {
        public int /*@a*/Len => s.Length * 2;
        public string /*@d*/Dbl() => s + s;
    }
    extension<T>(List<T> l)
    {
        public int /*@c*/Size => l.Count + 100;
    }
    public static string Twice(this object o) => "obj";
}
class P
{
    static void Main()
    {
        Console.WriteLine("abc".Len + " " + "abc".Length + " " + "x".Dbl() + "x".Twice());
        var l = new List<int> { 1 };
        Console.WriteLine(l.Size + " " + l.Count);
        Console.WriteLine(l is [.., 1]);
    }
}
