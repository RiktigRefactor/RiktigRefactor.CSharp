// ATTACK a field
// ATTACK b value
// ATTACK c @field
// ATTACK d @value
using System;
class W { public int Twice(int x) => -1; public int Thrice(int x) => -1; }
class P
{
    public static int /*@a*/Twice(int x) => 2 * x;
    public static int /*@b*/Thrice(int x) => 3 * x;
    public static int /*@c*/Twice2(int x) => 2 * x;
    public static int /*@d*/Thrice2(int x) => 3 * x;
}
class field { }
class value { }
class Prog
{
    static W? Prop { get { Console.WriteLine(P.Twice(1) + P.Twice2(1)); return field; } set { Console.WriteLine(P.Thrice(1) + P.Thrice2(1)); field = value; } }
    static void Main() { Prop = new W(); var _ = Prop; }
}
namespace N { class W { public static int Twice(int x) => -5; } }
