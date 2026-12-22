// ATTACK a Z
// ATTACK b W
// ATTACK c X
record B(int /*@a*/X);
record D(int /*@b*/X, int Y) : B(X);
record E(int /*@c*/Q, int Y) : B(Q);
class P { static void Main() { var d = new D(1, 2); var e = new E(3, 4); System.Console.WriteLine(d.GetType().GetProperties().Length + " " + e.GetType().GetProperties().Length + " " + (d == new D(1, 2)) + d.X + e.Q + e.X); } }
