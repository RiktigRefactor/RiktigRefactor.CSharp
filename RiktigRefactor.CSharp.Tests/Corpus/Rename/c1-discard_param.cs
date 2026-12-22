// ATTACK a _
class P { static void G(int /*@a*/x) { int.TryParse("7", out _); System.Console.WriteLine(x); } static void Main() { G(5); } }
