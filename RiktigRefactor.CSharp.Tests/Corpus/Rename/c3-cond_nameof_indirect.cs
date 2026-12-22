// ATTACK a TRACE2
// ATTACK b TRACE3
class /*@a*/DEBUG { }
class P { const string Sym = nameof(DEBUG); [System.Diagnostics.Conditional(Sym)] static void Log(int x) => System.Console.WriteLine("log" + x);
  const string /*@b*/TRACE = ""; const string Sym2 = nameof(TRACE) + ""; [System.Diagnostics.Conditional(Sym2)] static void Log2(int x) => System.Console.WriteLine("log2" + x);
  static int N() { System.Console.WriteLine("N"); return 1; } static void Main() { Log(N()); Log2(N()); } }
