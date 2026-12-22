// ATTACK a B
partial class /*@a*/A { public static int X = Log("A.X"); public static int Log(string s) { System.Console.WriteLine(s); return 1; } public int I = 1; }
partial class B { public static int Y = A.Log("B.Y"); public int J = 2; }
class P { static void Main() { System.Console.WriteLine(typeof(A) == typeof(B)); System.Console.WriteLine(B.Y); System.Console.WriteLine(A.X); object o = new A(); System.Console.WriteLine(o is B); } }
