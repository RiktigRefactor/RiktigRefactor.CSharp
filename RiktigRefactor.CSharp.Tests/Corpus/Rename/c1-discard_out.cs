// ATTACK a _
class P { static void Main() { int /*@a*/x = 5; int.TryParse("7", out _); System.Console.WriteLine(x); } }
