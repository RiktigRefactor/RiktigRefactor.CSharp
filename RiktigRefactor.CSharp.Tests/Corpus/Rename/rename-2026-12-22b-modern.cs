// ATTACK a twice
// ATTACK b Count
// ATTACK c s
// ATTACK d Size
// ATTACK e Length
// ATTACK f val
// ATTACK g Create
// ATTACK h Y
// ATTACK i X
using System;
using System.Collections.Generic;
static class Ext
{
    extension(string /*@c*/str)
    {
        public int /*@a*/Twice() => str.Length * 2;
        public int /*@b*/Size => str.Length + 100;
        public int /*@e*/Len2 => -1;
    }
    extension<T>(List<T> l)
    {
        public int /*@d*/Cnt => -5;
        public static List<T> /*@g*/Make() => new List<T>();
    }
    public static int twice(this string s) => -2;
}
partial class Part
{
    public partial int /*@h*/X { get; set; }
    public int Y;
}
partial class Part
{
    public partial int X { get => field + 1; set => field = value; }
}
class FieldUser
{
    int /*@f*/store;
    public int V { get => field; set { field = value; store = value; } }
    public int S => store;
}
class Pc(int /*@i*/y) { public int X = 5; public int Get() => y + X; }
class P
{
    static void Main()
    {
        Console.WriteLine("ab".Twice() + "ab".Size + "ab".Len2 + "ab".twice());
        Console.WriteLine(new List<int>().Cnt + List<int>.Make().Count);
        var p = new Part { X = 1, Y = 2 }; Console.WriteLine(p.X + p.Y);
        var f = new FieldUser { V = 3 }; Console.WriteLine(f.V + f.S);
        Console.WriteLine(new Pc(1).Get());
    }
}
