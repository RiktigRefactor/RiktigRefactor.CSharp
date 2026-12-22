// ATTACK a x
// ATTACK b x
class G<T> { public static int x; }
class D<T> : G<int> { public static int Get(int /*@a*/p) { x = 5; G<T>.x = 9; return x + p; } public int Get2() { int /*@b*/q = 1; x = 7; return x + q; } }
class P { static void Main() { System.Console.WriteLine(D<string>.Get(1)); System.Console.WriteLine(new D<string>().Get2()); System.Console.WriteLine(G<int>.x + " " + G<string>.x); } }
