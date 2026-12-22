// ATTACK a field
// ATTACK b value
// ATTACK c field
class C { static int /*@a*/backing = 10; int /*@b*/v2 = 1; public int A { get => field + backing; set => field = value + v2; } public int B { get; set => field = value * 2; } = 3;
  public int D { get { int /*@c*/tmp = 1; return tmp + field; } set; } }
class P { static void Main() { var c = new C(); c.A = 1; c.B = 2; c.D = 3; System.Console.WriteLine(c.A + " " + c.B + " " + c.D); } }
