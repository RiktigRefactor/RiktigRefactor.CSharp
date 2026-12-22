// ATTACK a Run
// ATTACK b Go
using System;
class P { static string Run(Func<int> f) => "func"; static string Run(Action a) => "action"; static int /*@b*/A() => 1; static void Go() { } static string /*@a*/Exec(Func<object> f) => "funcobj";
  static void Main() { Console.WriteLine(Run(() => 1) + Exec(() => "s") + Run(A) + Run(Go)); } }
