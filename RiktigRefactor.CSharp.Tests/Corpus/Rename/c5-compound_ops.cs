// ATTACK a w
// ATTACK b Acc
class /*@b*/V { public int /*@a*/x; public void operator +=(int k) { x += k; System.Console.WriteLine("inst+="); } public static V operator +(V a, int b) { System.Console.WriteLine("static+"); return new V { x = a.x + b }; } public void operator ++() { x++; } }
class P { static void Main() { var v = new V(); v += 5; v++; var w = v + 1; System.Console.WriteLine(v.x + w.x); } }
