// ATTACK a _
class P { static int /*@a*/x = 5; static void Main() { int.TryParse("7", out _); _ = 3; System.Console.WriteLine(x); } }
