// ATTACK a Y
// ATTACK b X
// ATTACK c X
class Pt { public int X; public int /*@a*/Z; public Pt? Next; public System.Collections.Generic.List<int> Items = new(); }
class P { static void Main() { int /*@b*/Z = 5, /*@c*/Items = 6; var p = new Pt { X = Z, Z = Items, Next = new Pt { Z = Z }, Items = { Z, Items } }; System.Console.WriteLine(p.X + p.Z + p.Next!.Z + p.Items.Count); } }
record struct W(int A);
static class Ex { public static Pt With(this Pt p) => p; }
