// ATTACK a x
// ATTACK b y
class Outer<T> { public static int x = 1; public int y = 2; public class Inner { public int F(int /*@a*/p) => x + p; } public int H() { int /*@b*/l = 3; System.Func<int> f = () => y + l; return f(); } }
class P { static void Main() { System.Console.WriteLine(new Outer<int>.Inner().F(10)); System.Console.WriteLine(new Outer<int>().H()); } }
