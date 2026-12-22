// ATTACK a Bar
// ATTACK b DEBUG
// ATTACK c TRACE2
class P { [System.Diagnostics.Conditional("DEBUG")] static void /*@a*/Foo(int x) => System.Console.WriteLine("dbg" + x); const string /*@b*/Sym = "DEBUG"; const string /*@c*/NOPE = "NOPE"; [System.Diagnostics.Conditional(Sym)] static void G() => System.Console.WriteLine("G"); [System.Diagnostics.Conditional(nameof(NOPE))] static void H() => System.Console.WriteLine("H"); static int N() { System.Console.WriteLine("N"); return 1; } static void Main() { Foo(N()); G(); H(); } }
