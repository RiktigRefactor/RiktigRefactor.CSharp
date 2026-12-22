// ATTACK a var
// ATTACK a_2 dynamic
// ATTACK a_3 nint
class /*@a_2*//*@a_3*//*@a*/W { public int V; public static implicit operator W(int i) => new W { V = i * 100 }; public override string ToString() => "W" + V; }
class P { static void Main() { var x = 5; System.Console.WriteLine(x); dynamic d = 6; System.Console.WriteLine(d); nint n = 7; System.Console.WriteLine(n); object o = 8; if (o is var z) System.Console.WriteLine(z); } }
