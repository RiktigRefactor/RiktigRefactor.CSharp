// ATTACK a _
class P { static int F() { System.Console.WriteLine("F"); return 9; } static void Main() { int /*@a*/x = 5; _ = F(); System.Console.WriteLine(x); } }
