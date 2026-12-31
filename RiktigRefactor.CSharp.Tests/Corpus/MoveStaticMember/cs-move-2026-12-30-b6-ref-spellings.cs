// ATTACK a Q
using System; using PA = P; using GA = G<int>;
class P { public static int /*@a*/F(int x) => x; }
class Z : P { public static int U() => F(1) + Z.F(2); }
class G<T> : P { public static int U(T t) => F(1) + G<T>.F(2) + G<string>.F(4); }
class M { P P = new(); int T() => P.F(8) + global::P.F(16) + PA.F(32) + GA.F(1) + @P.@F(2) + \u0050.F(3) + P /*c*/ . /*d*/ F /*e*/ (4) + (P.F(5)) + Z.F(6) + G<G<int>>.F(7);
 static void Main() { Console.WriteLine(new M().T() + Z.U() + G<int>.U(1)); Func<int, int> f = P.F, g = new(Z.F), h = new Func<int, int>(GA.F); Console.WriteLine(f(1) + g(2) + h(3)); Console.WriteLine(f == g); Console.WriteLine(f.Method == g.Method); } }
class Q { }
