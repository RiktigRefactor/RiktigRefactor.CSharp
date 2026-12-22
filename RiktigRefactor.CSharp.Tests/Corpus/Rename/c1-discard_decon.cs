// ATTACK a _
class P { static void Main() { int /*@a*/x = 5; int y; (_, y) = (1, 2); System.Console.WriteLine(x + " " + y); } }
