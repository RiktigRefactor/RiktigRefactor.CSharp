// ATTACK a B
partial class /*@a*/A { public int I = P.Log("A.I"); }
partial class B { public int J = P.Log("B.J"); }
class P { public static int Log(string s) { System.Console.WriteLine(s); return 1; } static void Main() { new A(); System.Console.WriteLine("--"); new B(); } }
