// ATTACK a EXP002
#pragma warning disable EXP001
class /*@a*/EXP001 { }
class P { [System.Diagnostics.CodeAnalysis.Experimental(nameof(EXP001))] static void F() => System.Console.WriteLine("F"); static void Main() { F(); } }
