// ATTACK a when
// ATTACK b checked2
// ATTACK c get
// ATTACK d add
// ATTACK e init
using System;
class P { static bool /*@a*/F(int i) => i > 1; static int /*@b*/B(int i) => i; static int v; static int /*@c*/G() => v; static int /*@d*/H(int i) => v += i; static int /*@e*/K() => 1; static int Q { get { G(); return G(); } set { H(value); K(); } } static void Main() { object o = 2; switch (o) { case int i when F(i): Console.WriteLine("y"); break; default: Console.WriteLine("n"); break; } try { throw new Exception(); } catch (Exception) when (F(3)) { Console.WriteLine("c"); } Q = 4; Console.WriteLine(Q + B(1)); } }
