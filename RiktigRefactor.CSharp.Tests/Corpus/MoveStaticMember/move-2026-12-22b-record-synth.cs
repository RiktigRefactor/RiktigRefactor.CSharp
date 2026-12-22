// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
// ATTACK e Q
// ATTACK f Q
// ATTACK g QS
// ATTACK h QS
// ATTACK i QC
// ATTACK j QC
// ATTACK k Q
// ATTACK l Q
// ATTACK m Semi
// ATTACK n SemiRec
// ATTACK o Prim
// ATTACK p Q
using System;
using System.Text;
record Q(int X) { }
record struct QS(int X) { }
class QC { }
class Semi;
record SemiRec(int Y);
class Prim(int z) { public int Z => z; }
class P
{
    public static new string /*@a*/ToString() => "static ToString";
    public static new int /*@b*/GetHashCode() => 1;
    public static bool /*@c*/Equals(Q? other) => true;
    public static bool /*@d*/PrintMembers(StringBuilder sb) => true;
    public static void /*@e*/Deconstruct(out int X) { X = 100; }
    public static Type /*@f*/EqualityContract => typeof(int);
}
class P2
{
    public static new string /*@g*/ToString() => "static ToString";
    public static bool /*@h*/Equals(QS other) => true;
}
class P3
{
    public static new string /*@i*/ToString() => "static";
    public static new bool /*@j*/Equals(object? o) => true;
}
class P4
{
    public static int /*@k*/X2 => 9;
    public static int /*@l*/x = 9;
    public static int /*@m*/M() => 1;
    public static int /*@n*/N() => 2;
    public static int /*@o*/z => 3;
    public static Q /*@p*/Clone() => new Q(5);
}
class Prog
{
    static void Main()
    {
        var q = new Q(1); q.Deconstruct(out int y);
        Console.WriteLine(q + " " + q.GetHashCode().Equals(new Q(1).GetHashCode()) + q.Equals(new Q(2)) + y + new QS(1) + new QS(1).Equals(new QS(2)) + new QC().Equals(new QC()));
        Console.WriteLine(P.ToString() + P.GetHashCode() + P.Equals(null) + P.EqualityContract + P2.ToString() + P2.Equals(default(QS)) + P3.Equals((object?)null) + P3.ToString() + P4.X2 + P4.x + P4.M() + P4.N() + P4.z + new Prim(4).Z + (q with { X = 3 }) + P4.Clone());
    }
}
