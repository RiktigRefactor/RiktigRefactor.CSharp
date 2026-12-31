// ATTACK a Q --widen-accessibility
using System; using static P; using static R;
class R { public static string H(long i) => "R"; }
class M { static void Main() { Console.WriteLine(H(1)); Console.WriteLine(F()); } }
class P { static string H(int i) => "P"; public static string /*@a*/F() => H(1); }
class Q { }
