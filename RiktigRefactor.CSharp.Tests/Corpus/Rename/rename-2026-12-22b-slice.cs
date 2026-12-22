// ATTACK a Length
// ATTACK b Count
// ATTACK c Slice
// ATTACK d Cut
// ATTACK e Size
// ATTACK f Count
// ATTACK g Length
using System;
class L
{
    public int /*@a*/Size => 5;
    public int Count => 3;
    public int this[int i] => i;
    public string /*@c*/Sub(int a, int b) => $"sub {a} {b}";
}
class M
{
    public int /*@e*/Length => 4;
    public int /*@f*/Total => 8;
    public int this[int i] => i;
    public string /*@d*/Slice(int a, int b) => $"slice {a} {b}";
}
class N
{
    public int /*@b*/Length => 6;
    public int this[int i] => i * 2;
    public int this[Index i] => -1;
}
class O
{
    public int /*@g*/Len => 2;
    public int Count => 9;
    public int this[int i] => i;
}
class P
{
    static void Main()
    {
        Console.WriteLine(new L()[^1]);
        var m = new M();
        Console.WriteLine(m[^1]);
        Console.WriteLine(m[1..^1]);
        Console.WriteLine(new N()[^1]);
        Console.WriteLine(new O()[^1]);
        if (new M() is [0, .., 3]) Console.WriteLine("list");
        if (new O() is [0, ..]) Console.WriteLine("list O");
    }
}
