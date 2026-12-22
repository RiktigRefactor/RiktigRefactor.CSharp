// ATTACK a field
// ATTACK b field
// ATTACK c field
class C { int /*@a*/count = 1; static int /*@c*/sc = 5; public int Count { get { return count; } set { count = value; } } public int Next => count + 1; public int S { get => sc; set => sc = value; }
  public int L { get { int /*@b*/tmp = 7; return tmp + count; } } }
class P { static void Main() { var c = new C(); c.Count = 5; System.Console.WriteLine(c.Count + " " + c.Next + " " + c.L); var d = new C(); d.S = 9; System.Console.WriteLine(c.S + " " + d.Count); } }
