// ATTACK a Size
// ATTACK b n
// ATTACK c fld2
// ATTACK d Next2
// ATTACK e SF2
// ATTACK f q
// ATTACK g w
// ATTACK h Renamed
// ATTACK i Size
// ATTACK j zz
using System;
using System.Linq;
unsafe class Box
{
    public int /*@a*/Count = 3;
    public int /*@c*/fld = 4;
    public Box? /*@d*/Next;
    public static int /*@e*/SF = 6;
    public int /*@i*/Cnt { get; set; } = 8;
}
struct S { public int /*@j*/z; }
unsafe class P
{
    static void Main()
    {
        var box = new Box { Next = new Box() };
        int /*@b*/local = 5;
        Box? nb = box;
        S s = new S { z = 9 }; S* ps = &s;
        Console.WriteLine(new { box.Count });
        Console.WriteLine(new { local });
        Console.WriteLine(new { nb?.fld });
        Console.WriteLine(new { box.Next!.Next });
        Console.WriteLine(new { Box.SF });
        Console.WriteLine(new { nb?.Next?.Cnt });
        Console.WriteLine(new { s.z });
        Console.WriteLine(new { global::Box.SF });
        var qs = from /*@f*/x in new[] { 1, 2 } let /*@g*/y = x * 2 select new { x, y };
        Console.WriteLine(string.Join(";", qs));
        var an = new { /*@h*/Named = 1 };
        Console.WriteLine(an.Named + " " + an);
    }
}
